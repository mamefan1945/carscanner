package defpackage;

import androidx.tracing.Trace;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i21 extends p91 {
    public int a;

    public i21(int i) {
        this.metadata = wq1.EmptyGroup;
        this.elements = is.EMPTY_OBJECTS;
        this.nodes = hv1.a;
        this.head = Integer.MAX_VALUE;
        this.tail = Integer.MAX_VALUE;
        if (i >= 0) {
            e(i == 7 ? 8 : i + ((i - 1) / 7));
        } else {
            jj1.h("Capacity must be a positive value.");
            throw null;
        }
    }

    public final boolean a(Object obj) {
        int i = this._size;
        int iC = c(obj);
        this.elements[iC] = obj;
        long[] jArr = this.nodes;
        int i2 = this.head;
        jArr[iC] = (((long) i2) & hv1.NodeLinkMask) | 4611686016279904256L;
        if (i2 != Integer.MAX_VALUE) {
            jArr[i2] = ((hv1.NodeLinkMask & ((long) iC)) << 31) | (jArr[i2] & hv1.NodeMetaAndNextMask);
        }
        this.head = iC;
        if (this.tail == Integer.MAX_VALUE) {
            this.tail = iC;
        }
        return this._size != i;
    }

    public final void b() {
        this._size = 0;
        long[] jArr = this.metadata;
        if (jArr != wq1.EmptyGroup) {
            nb.D(jArr, -9187201950435737472L);
            long[] jArr2 = this.metadata;
            int i = this._capacity;
            int i2 = i >> 3;
            long j = 255 << ((i & 7) << 3);
            jArr2[i2] = (jArr2[i2] & (~j)) | j;
        }
        nb.C(this.elements, null, 0, this._capacity);
        nb.D(this.nodes, 4611686018427387903L);
        this.head = Integer.MAX_VALUE;
        this.tail = Integer.MAX_VALUE;
        int i3 = this._capacity;
        this.a = (i3 == 7 ? 6 : i3 - (i3 / 8)) - this._size;
    }

    public final int c(Object obj) {
        int i;
        long j;
        long j2;
        long j3;
        int i2 = 0;
        int iHashCode = obj != null ? obj.hashCode() : 0;
        int i3 = wq1.MurmurHashC1;
        int i4 = iHashCode * wq1.MurmurHashC1;
        int i5 = i4 ^ (i4 << 16);
        int i6 = i5 >>> 7;
        int i7 = i5 & Trace.MAX_TRACE_LABEL_LENGTH;
        int i8 = this._capacity;
        int i9 = i6 & i8;
        int i10 = 0;
        while (true) {
            long[] jArr = this.metadata;
            int i11 = i9 >> 3;
            int i12 = (i9 & 7) << 3;
            long j4 = ((jArr[i11 + 1] << (64 - i12)) & ((-i12) >> 63)) | (jArr[i11] >>> i12);
            long j5 = i7;
            long j6 = j4 ^ (j5 * wq1.BitmaskLsb);
            long j7 = (j6 - wq1.BitmaskLsb) & (~j6) & (-9187201950435737472L);
            while (j7 != 0) {
                int iNumberOfTrailingZeros = ((Long.numberOfTrailingZeros(j7) >> 3) + i9) & i8;
                int i13 = i3;
                if (im0.c(this.elements[iNumberOfTrailingZeros], obj)) {
                    return iNumberOfTrailingZeros;
                }
                j7 &= j7 - 1;
                i3 = i13;
            }
            int i14 = i3;
            if ((j4 & ((~j4) << 6) & (-9187201950435737472L)) != 0) {
                int iD = d(i6);
                if (this.a != 0 || ((this.metadata[iD >> 3] >> ((iD & 7) << 3)) & 255) == 254) {
                    i = 0;
                    j = 255;
                    j2 = j5;
                    j3 = 128;
                } else {
                    int i15 = this._capacity;
                    if (i15 > 8) {
                        j3 = 128;
                        j = 255;
                        if (Long.compare((((long) this._size) * 32) ^ Long.MIN_VALUE, (((long) i15) * 25) ^ Long.MIN_VALUE) <= 0) {
                            long[] jArr2 = this.metadata;
                            if (jArr2 == null) {
                                i = 0;
                                j2 = j5;
                            } else {
                                int i16 = this._capacity;
                                Object[] objArr = this.elements;
                                long[] jArr3 = this.nodes;
                                long[] jArr4 = new long[i16];
                                char c = '\b';
                                j2 = j5;
                                long j8 = hv1.InvalidMapping;
                                Arrays.fill(jArr4, 0, i16, hv1.InvalidMapping);
                                int i17 = (i16 + 7) >> 3;
                                i = 0;
                                while (i2 < i17) {
                                    char c2 = c;
                                    long j9 = jArr2[i2] & (-9187201950435737472L);
                                    jArr2[i2] = (-72340172838076674L) & ((~j9) + (j9 >>> 7));
                                    i2++;
                                    c = c2;
                                    j8 = j8;
                                }
                                long j10 = j8;
                                int length = jArr2.length;
                                int i18 = length - 1;
                                int i19 = length - 2;
                                jArr2[i19] = (jArr2[i19] & 72057594037927935L) | (-72057594037927936L);
                                jArr2[i18] = jArr2[0];
                                int i20 = 0;
                                while (i20 != i16) {
                                    int i21 = i20 >> 3;
                                    int i22 = (i20 & 7) << 3;
                                    long j11 = (jArr2[i21] >> i22) & 255;
                                    if (j11 != 128 && j11 == 254) {
                                        Object obj2 = objArr[i20];
                                        int iHashCode2 = (obj2 != null ? obj2.hashCode() : 0) * i14;
                                        int i23 = iHashCode2 ^ (iHashCode2 << 16);
                                        int i24 = i23 >>> 7;
                                        int iD2 = d(i24);
                                        int i25 = i24 & i16;
                                        if (((iD2 - i25) & i16) / 8 == ((i20 - i25) & i16) / 8) {
                                            jArr2[i21] = (((long) (i23 & Trace.MAX_TRACE_LABEL_LENGTH)) << i22) | (jArr2[i21] & (~(255 << i22)));
                                            if (jArr4[i20] == j10) {
                                                long j12 = i20;
                                                jArr4[i20] = j12 | (j12 << 32);
                                            }
                                            jArr2[jArr2.length - 1] = jArr2[0];
                                            i20++;
                                        } else {
                                            int i26 = iD2 >> 3;
                                            long j13 = jArr2[i26];
                                            int i27 = (iD2 & 7) << 3;
                                            if (((j13 >> i27) & 255) == 128) {
                                                jArr2[i26] = (j13 & (~(255 << i27))) | (((long) (i23 & Trace.MAX_TRACE_LABEL_LENGTH)) << i27);
                                                jArr2[i21] = (jArr2[i21] & (~(255 << i22))) | (128 << i22);
                                                objArr[iD2] = objArr[i20];
                                                objArr[i20] = null;
                                                jArr3[iD2] = jArr3[i20];
                                                jArr3[i20] = 4611686018427387903L;
                                                int i28 = (int) ((jArr4[i20] >> 32) & 4294967295L);
                                                if (i28 != Integer.MAX_VALUE) {
                                                    jArr4[i28] = (jArr4[i28] & (-4294967296L)) | ((long) iD2);
                                                    jArr4[i20] = (jArr4[i20] & 4294967295L) | (-4294967296L);
                                                } else {
                                                    jArr4[i20] = 9223372032559808512L | ((long) iD2);
                                                }
                                                jArr4[iD2] = (((long) i20) << 32) | hv1.NodeLinkMask;
                                            } else {
                                                jArr2[i26] = (((long) (i23 & Trace.MAX_TRACE_LABEL_LENGTH)) << i27) | (j13 & (~(255 << i27)));
                                                Object obj3 = objArr[iD2];
                                                objArr[iD2] = objArr[i20];
                                                objArr[i20] = obj3;
                                                long j14 = jArr3[iD2];
                                                jArr3[iD2] = jArr3[i20];
                                                jArr3[i20] = j14;
                                                int i29 = (int) ((jArr4[i20] >> 32) & 4294967295L);
                                                if (i29 != Integer.MAX_VALUE) {
                                                    long j15 = iD2;
                                                    jArr4[i29] = (jArr4[i29] & (-4294967296L)) | j15;
                                                    jArr4[i20] = (jArr4[i20] & 4294967295L) | (j15 << 32);
                                                } else {
                                                    long j16 = iD2;
                                                    jArr4[i20] = j16 | (j16 << 32);
                                                    i29 = i20;
                                                }
                                                jArr4[iD2] = (((long) i29) << 32) | ((long) i20);
                                                i20--;
                                            }
                                            jArr2[jArr2.length - 1] = jArr2[0];
                                            i20++;
                                            i16 = i16;
                                        }
                                    } else {
                                        i20++;
                                    }
                                }
                                int i30 = this._capacity;
                                long[] jArr5 = wq1.EmptyGroup;
                                this.a = (i30 == 7 ? 6 : i30 - (i30 / 8)) - this._size;
                                long[] jArr6 = this.nodes;
                                int length2 = jArr6.length;
                                for (int i31 = 0; i31 < length2; i31++) {
                                    long j17 = jArr6[i31];
                                    int i32 = (int) ((j17 >> 31) & hv1.NodeLinkMask);
                                    int i33 = (int) (j17 & hv1.NodeLinkMask);
                                    jArr6[i31] = (((j17 & hv1.NodeMetaMask) | ((long) (i32 == Integer.MAX_VALUE ? Integer.MAX_VALUE : (int) (jArr4[i32] & 4294967295L)))) << 31) | ((long) (i33 == Integer.MAX_VALUE ? Integer.MAX_VALUE : (int) (jArr4[i33] & 4294967295L)));
                                }
                                int i34 = this.head;
                                if (i34 != Integer.MAX_VALUE) {
                                    this.head = (int) (jArr4[i34] & 4294967295L);
                                }
                                int i35 = this.tail;
                                if (i35 != Integer.MAX_VALUE) {
                                    this.tail = (int) (jArr4[i35] & 4294967295L);
                                }
                            }
                        }
                        iD = d(i6);
                    } else {
                        j = 255;
                        j3 = 128;
                    }
                    i = 0;
                    j2 = j5;
                    int i36 = this._capacity;
                    long[] jArr7 = wq1.EmptyGroup;
                    int i37 = i36 == 0 ? 6 : (i36 * 2) + 1;
                    long[] jArr8 = this.metadata;
                    Object[] objArr2 = this.elements;
                    long[] jArr9 = this.nodes;
                    int[] iArr = new int[i36];
                    e(i37);
                    long[] jArr10 = this.metadata;
                    Object[] objArr3 = this.elements;
                    long[] jArr11 = this.nodes;
                    int i38 = this._capacity;
                    int i39 = 0;
                    while (i39 < i36) {
                        if (((jArr8[i39 >> 3] >> ((i39 & 7) << 3)) & j) < j3) {
                            Object obj4 = objArr2[i39];
                            int iHashCode3 = (obj4 != null ? obj4.hashCode() : 0) * i14;
                            int i40 = iHashCode3 ^ (iHashCode3 << 16);
                            int iD3 = d(i40 >>> 7);
                            long j18 = i40 & Trace.MAX_TRACE_LABEL_LENGTH;
                            int i41 = iD3 >> 3;
                            int i42 = (iD3 & 7) << 3;
                            long j19 = (jArr10[i41] & (~(j << i42))) | (j18 << i42);
                            jArr10[i41] = j19;
                            jArr10[(((iD3 - 7) & i38) + (i38 & 7)) >> 3] = j19;
                            objArr3[iD3] = obj4;
                            jArr11[iD3] = jArr9[i39];
                            iArr[i39] = iD3;
                        }
                        i39++;
                        i36 = i36;
                        jArr8 = jArr8;
                    }
                    long[] jArr12 = this.nodes;
                    int length3 = jArr12.length;
                    for (int i43 = 0; i43 < length3; i43++) {
                        long j20 = jArr12[i43];
                        int i44 = (int) ((j20 >> 31) & hv1.NodeLinkMask);
                        int i45 = (int) (j20 & hv1.NodeLinkMask);
                        jArr12[i43] = (((j20 & hv1.NodeMetaMask) | ((long) (i44 == Integer.MAX_VALUE ? Integer.MAX_VALUE : iArr[i44]))) << 31) | ((long) (i45 == Integer.MAX_VALUE ? Integer.MAX_VALUE : iArr[i45]));
                    }
                    int i46 = this.head;
                    if (i46 != Integer.MAX_VALUE) {
                        this.head = iArr[i46];
                    }
                    int i47 = this.tail;
                    if (i47 != Integer.MAX_VALUE) {
                        this.tail = iArr[i47];
                    }
                    iD = d(i6);
                }
                this._size++;
                int i48 = this.a;
                long[] jArr13 = this.metadata;
                int i49 = iD >> 3;
                long j21 = jArr13[i49];
                int i50 = (iD & 7) << 3;
                if (((j21 >> i50) & j) == j3) {
                    i = 1;
                }
                this.a = i48 - i;
                int i51 = this._capacity;
                long j22 = (j21 & (~(j << i50))) | (j2 << i50);
                jArr13[i49] = j22;
                jArr13[(((iD - 7) & i51) + (i51 & 7)) >> 3] = j22;
                return iD;
            }
            i10 += 8;
            i9 = (i9 + i10) & i8;
            i3 = i14;
        }
    }

    public final int d(int i) {
        int i2 = this._capacity;
        int i3 = i & i2;
        int i4 = 0;
        while (true) {
            long[] jArr = this.metadata;
            int i5 = i3 >> 3;
            int i6 = (i3 & 7) << 3;
            long j = ((jArr[i5 + 1] << (64 - i6)) & ((-i6) >> 63)) | (jArr[i5] >>> i6);
            long j2 = j & ((~j) << 7) & (-9187201950435737472L);
            if (j2 != 0) {
                return (i3 + (Long.numberOfTrailingZeros(j2) >> 3)) & i2;
            }
            i4 += 8;
            i3 = (i3 + i4) & i2;
        }
    }

    public final void e(int i) {
        int iMax;
        long[] jArr;
        long[] jArr2;
        if (i > 0) {
            long[] jArr3 = wq1.EmptyGroup;
            iMax = Math.max(7, i > 0 ? (-1) >>> Integer.numberOfLeadingZeros(i) : 0);
        } else {
            iMax = 0;
        }
        this._capacity = iMax;
        if (iMax == 0) {
            jArr = wq1.EmptyGroup;
        } else {
            int i2 = ((iMax + 15) & (-8)) >> 3;
            long[] jArr4 = new long[i2];
            Arrays.fill(jArr4, 0, i2, -9187201950435737472L);
            jArr = jArr4;
        }
        this.metadata = jArr;
        int i3 = iMax >> 3;
        long j = 255 << ((iMax & 7) << 3);
        jArr[i3] = (jArr[i3] & (~j)) | j;
        int i4 = this._capacity;
        long[] jArr5 = wq1.EmptyGroup;
        this.a = (i4 == 7 ? 6 : i4 - (i4 / 8)) - this._size;
        this.elements = iMax == 0 ? is.EMPTY_OBJECTS : new Object[iMax];
        if (iMax == 0) {
            jArr2 = hv1.a;
        } else {
            long[] jArr6 = new long[iMax];
            Arrays.fill(jArr6, 0, iMax, 4611686018427387903L);
            jArr2 = jArr6;
        }
        this.nodes = jArr2;
    }

    public final void f(Object obj) {
        int iC = c(obj);
        this.elements[iC] = obj;
        long[] jArr = this.nodes;
        int i = this.head;
        jArr[iC] = (((long) i) & hv1.NodeLinkMask) | 4611686016279904256L;
        if (i != Integer.MAX_VALUE) {
            jArr[i] = ((hv1.NodeLinkMask & ((long) iC)) << 31) | (jArr[i] & hv1.NodeMetaAndNextMask);
        }
        this.head = iC;
        if (this.tail == Integer.MAX_VALUE) {
            this.tail = iC;
        }
    }

    public final boolean g(Object obj) {
        int iNumberOfTrailingZeros;
        int iHashCode = obj.hashCode() * wq1.MurmurHashC1;
        int i = iHashCode ^ (iHashCode << 16);
        int i2 = i & Trace.MAX_TRACE_LABEL_LENGTH;
        int i3 = this._capacity;
        int i4 = (i >>> 7) & i3;
        int i5 = 0;
        loop0: while (true) {
            long[] jArr = this.metadata;
            int i6 = i4 >> 3;
            int i7 = (i4 & 7) << 3;
            long j = ((jArr[i6 + 1] << (64 - i7)) & ((-i7) >> 63)) | (jArr[i6] >>> i7);
            long j2 = (((long) i2) * wq1.BitmaskLsb) ^ j;
            for (long j3 = (~j2) & (j2 - wq1.BitmaskLsb) & (-9187201950435737472L); j3 != 0; j3 &= j3 - 1) {
                iNumberOfTrailingZeros = ((Long.numberOfTrailingZeros(j3) >> 3) + i4) & i3;
                if (im0.c(this.elements[iNumberOfTrailingZeros], obj)) {
                    break loop0;
                }
            }
            if ((j & ((~j) << 6) & (-9187201950435737472L)) != 0) {
                iNumberOfTrailingZeros = -1;
                break;
            }
            i5 += 8;
            i4 = (i4 + i5) & i3;
        }
        boolean z = iNumberOfTrailingZeros >= 0;
        if (z) {
            this._size--;
            long[] jArr2 = this.metadata;
            int i8 = this._capacity;
            int i9 = iNumberOfTrailingZeros >> 3;
            int i10 = (iNumberOfTrailingZeros & 7) << 3;
            long j4 = (jArr2[i9] & (~(255 << i10))) | (254 << i10);
            jArr2[i9] = j4;
            jArr2[(((iNumberOfTrailingZeros - 7) & i8) + (i8 & 7)) >> 3] = j4;
            this.elements[iNumberOfTrailingZeros] = null;
            long[] jArr3 = this.nodes;
            long j5 = jArr3[iNumberOfTrailingZeros];
            int i11 = (int) ((j5 >> 31) & hv1.NodeLinkMask);
            int i12 = (int) (j5 & hv1.NodeLinkMask);
            if (i11 != Integer.MAX_VALUE) {
                jArr3[i11] = (jArr3[i11] & hv1.NodeMetaAndPreviousMask) | (((long) i12) & hv1.NodeLinkMask);
            } else {
                this.head = i12;
            }
            if (i12 != Integer.MAX_VALUE) {
                jArr3[i12] = ((((long) i11) & hv1.NodeLinkMask) << 31) | (jArr3[i12] & hv1.NodeMetaAndNextMask);
            } else {
                this.tail = i11;
            }
            jArr3[iNumberOfTrailingZeros] = 4611686018427387903L;
        }
        return z;
    }
}
