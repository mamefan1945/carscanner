package defpackage;

import androidx.tracing.Trace;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j21 extends vq1 {
    public int a;

    public j21(int i) {
        this.metadata = wq1.EmptyGroup;
        Object[] objArr = is.EMPTY_OBJECTS;
        this.keys = objArr;
        this.values = objArr;
        if (i >= 0) {
            d(i == 7 ? 8 : i + ((i - 1) / 7));
        } else {
            jj1.h("Capacity must be a positive value.");
            throw null;
        }
    }

    public final int c(int i) {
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

    public final void d(int i) {
        int iMax;
        long[] jArr;
        if (i > 0) {
            long[] jArr2 = wq1.EmptyGroup;
            iMax = Math.max(7, i > 0 ? (-1) >>> Integer.numberOfLeadingZeros(i) : 0);
        } else {
            iMax = 0;
        }
        this._capacity = iMax;
        if (iMax == 0) {
            jArr = wq1.EmptyGroup;
        } else {
            int i2 = ((iMax + 15) & (-8)) >> 3;
            long[] jArr3 = new long[i2];
            Arrays.fill(jArr3, 0, i2, -9187201950435737472L);
            int i3 = iMax >> 3;
            long j = 255 << ((iMax & 7) << 3);
            jArr3[i3] = (jArr3[i3] & (~j)) | j;
            jArr = jArr3;
        }
        this.metadata = jArr;
        int i4 = this._capacity;
        long[] jArr4 = wq1.EmptyGroup;
        this.a = (i4 == 7 ? 6 : i4 - (i4 / 8)) - this._size;
        this.keys = iMax == 0 ? is.EMPTY_OBJECTS : new Object[iMax];
        this.values = iMax == 0 ? is.EMPTY_OBJECTS : new Object[iMax];
    }

    public final Object e(Object obj) {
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
                if (im0.c(this.keys[iNumberOfTrailingZeros], obj)) {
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
        if (iNumberOfTrailingZeros < 0) {
            return null;
        }
        this._size--;
        long[] jArr2 = this.metadata;
        int i8 = this._capacity;
        int i9 = iNumberOfTrailingZeros >> 3;
        int i10 = (iNumberOfTrailingZeros & 7) << 3;
        long j4 = (jArr2[i9] & (~(255 << i10))) | (254 << i10);
        jArr2[i9] = j4;
        jArr2[(((iNumberOfTrailingZeros - 7) & i8) + (i8 & 7)) >> 3] = j4;
        this.keys[iNumberOfTrailingZeros] = null;
        Object[] objArr = this.values;
        Object obj2 = objArr[iNumberOfTrailingZeros];
        objArr[iNumberOfTrailingZeros] = null;
        return obj2;
    }

    public final void f(Object obj, Object obj2) {
        long j;
        long j2;
        int i;
        int i2;
        long j3;
        int iNumberOfTrailingZeros;
        int i3;
        long[] jArr;
        Object obj3 = obj;
        int iHashCode = obj3.hashCode();
        int i4 = wq1.MurmurHashC1;
        int i5 = iHashCode * wq1.MurmurHashC1;
        int i6 = i5 ^ (i5 << 16);
        int i7 = i6 >>> 7;
        int i8 = i6 & Trace.MAX_TRACE_LABEL_LENGTH;
        int i9 = this._capacity;
        int i10 = i7 & i9;
        int i11 = 0;
        loop0: while (true) {
            long[] jArr2 = this.metadata;
            int i12 = i10 >> 3;
            int i13 = (i10 & 7) << 3;
            int i14 = 1;
            int i15 = i11;
            int i16 = 0;
            long j4 = (((-i13) >> 63) & (jArr2[i12 + 1] << (64 - i13))) | (jArr2[i12] >>> i13);
            long j5 = i8;
            long j6 = j4 ^ (j5 * wq1.BitmaskLsb);
            long j7 = (j6 - wq1.BitmaskLsb) & (~j6) & (-9187201950435737472L);
            while (j7 != 0) {
                iNumberOfTrailingZeros = ((Long.numberOfTrailingZeros(j7) >> 3) + i10) & i9;
                int i17 = i4;
                if (im0.c(this.keys[iNumberOfTrailingZeros], obj3)) {
                    break loop0;
                }
                j7 &= j7 - 1;
                i4 = i17;
            }
            int i18 = i4;
            if ((j4 & ((~j4) << 6) & (-9187201950435737472L)) != 0) {
                int iC = c(i7);
                long j8 = 255;
                if (this.a != 0 || ((this.metadata[iC >> 3] >> ((iC & 7) << 3)) & 255) == 254) {
                    j = j5;
                    j2 = 255;
                    i = 1;
                    i2 = 0;
                    j3 = 128;
                } else {
                    int i19 = this._capacity;
                    if (i19 > 8) {
                        j3 = 128;
                        j = j5;
                        int i20 = 8;
                        if (Long.compare((((long) this._size) * 32) ^ Long.MIN_VALUE, (((long) i19) * 25) ^ Long.MIN_VALUE) <= 0) {
                            long[] jArr3 = this.metadata;
                            int i21 = this._capacity;
                            Object[] objArr = this.keys;
                            Object[] objArr2 = this.values;
                            int i22 = (i21 + 7) >> 3;
                            int i23 = 0;
                            while (i23 < i22) {
                                int i24 = i20;
                                long j9 = jArr3[i23] & (-9187201950435737472L);
                                jArr3[i23] = (-72340172838076674L) & ((~j9) + (j9 >>> 7));
                                i23++;
                                i20 = i24;
                                i14 = i14;
                                i16 = i16;
                                j8 = j8;
                            }
                            j2 = j8;
                            i = i14;
                            i2 = i16;
                            int i25 = i20;
                            jArr3.getClass();
                            int length = jArr3.length;
                            int i26 = length - 1;
                            int i27 = length - 2;
                            jArr3[i27] = (jArr3[i27] & 72057594037927935L) | (-72057594037927936L);
                            jArr3[i26] = jArr3[i2];
                            int i28 = i2;
                            while (i28 != i21) {
                                int i29 = i28 >> 3;
                                int i30 = (i28 & 7) << 3;
                                long j10 = (jArr3[i29] >> i30) & j2;
                                if (j10 != 128 && j10 == 254) {
                                    Object obj4 = objArr[i28];
                                    int iHashCode2 = (obj4 != null ? obj4.hashCode() : i2) * i18;
                                    int i31 = iHashCode2 ^ (iHashCode2 << 16);
                                    int i32 = i31 >>> 7;
                                    int iC2 = c(i32);
                                    int i33 = i32 & i21;
                                    if (((iC2 - i33) & i21) / 8 == ((i28 - i33) & i21) / i25) {
                                        jArr3[i29] = (((long) (i31 & Trace.MAX_TRACE_LABEL_LENGTH)) << i30) | ((~(j2 << i30)) & jArr3[i29]);
                                        jArr3[jArr3.length - 1] = jArr3[i2];
                                        i28++;
                                        i25 = i25;
                                    } else {
                                        int i34 = i25;
                                        int i35 = iC2 >> 3;
                                        long j11 = jArr3[i35];
                                        int i36 = (iC2 & 7) << 3;
                                        if (((j11 >> i36) & j2) == 128) {
                                            jArr3[i35] = ((~(j2 << i36)) & j11) | (((long) (i31 & Trace.MAX_TRACE_LABEL_LENGTH)) << i36);
                                            jArr3[i29] = (jArr3[i29] & (~(j2 << i30))) | (128 << i30);
                                            objArr[iC2] = objArr[i28];
                                            objArr[i28] = null;
                                            objArr2[iC2] = objArr2[i28];
                                            objArr2[i28] = null;
                                        } else {
                                            jArr3[i35] = (((long) (i31 & Trace.MAX_TRACE_LABEL_LENGTH)) << i36) | ((~(j2 << i36)) & j11);
                                            Object obj5 = objArr[iC2];
                                            objArr[iC2] = objArr[i28];
                                            objArr[i28] = obj5;
                                            Object obj6 = objArr2[iC2];
                                            objArr2[iC2] = objArr2[i28];
                                            objArr2[i28] = obj6;
                                            i28--;
                                        }
                                        jArr3[jArr3.length - 1] = jArr3[i2];
                                        i28++;
                                        i25 = i34;
                                        i7 = i7;
                                    }
                                } else {
                                    i28++;
                                }
                            }
                            i3 = i7;
                            int i37 = this._capacity;
                            long[] jArr4 = wq1.EmptyGroup;
                            this.a = (i37 == 7 ? 6 : i37 - (i37 / 8)) - this._size;
                        }
                        iC = c(i3);
                    } else {
                        j = j5;
                        j3 = 128;
                    }
                    i3 = i7;
                    j2 = 255;
                    i = 1;
                    i2 = 0;
                    int i38 = this._capacity;
                    long[] jArr5 = wq1.EmptyGroup;
                    int i39 = i38 == 0 ? 6 : (i38 * 2) + 1;
                    long[] jArr6 = this.metadata;
                    Object[] objArr3 = this.keys;
                    Object[] objArr4 = this.values;
                    d(i39);
                    long[] jArr7 = this.metadata;
                    Object[] objArr5 = this.keys;
                    Object[] objArr6 = this.values;
                    int i40 = this._capacity;
                    int i41 = 0;
                    while (i41 < i38) {
                        if (((jArr6[i41 >> 3] >> ((i41 & 7) << 3)) & 255) < j3) {
                            Object obj7 = objArr3[i41];
                            int iHashCode3 = (obj7 != null ? obj7.hashCode() : 0) * i18;
                            int i42 = iHashCode3 ^ (iHashCode3 << 16);
                            int iC3 = c(i42 >>> 7);
                            jArr = jArr7;
                            long j12 = i42 & Trace.MAX_TRACE_LABEL_LENGTH;
                            int i43 = iC3 >> 3;
                            int i44 = (iC3 & 7) << 3;
                            long j13 = (jArr[i43] & (~(255 << i44))) | (j12 << i44);
                            jArr[i43] = j13;
                            jArr[(((iC3 - 7) & i40) + (i40 & 7)) >> 3] = j13;
                            objArr5[iC3] = obj7;
                            objArr6[iC3] = objArr4[i41];
                        } else {
                            jArr = jArr7;
                        }
                        i41++;
                        jArr7 = jArr;
                        i38 = i38;
                    }
                    iC = c(i3);
                }
                this._size++;
                int i45 = this.a;
                long[] jArr8 = this.metadata;
                int i46 = iC >> 3;
                long j14 = jArr8[i46];
                int i47 = (iC & 7) << 3;
                if (((j14 >> i47) & j2) != j3) {
                    i = i2;
                }
                this.a = i45 - i;
                int i48 = this._capacity;
                long j15 = (j14 & (~(j2 << i47))) | (j << i47);
                jArr8[i46] = j15;
                jArr8[(((iC - 7) & i48) + (i48 & 7)) >> 3] = j15;
                iNumberOfTrailingZeros = ~iC;
                break;
            }
            i11 = i15 + 8;
            i10 = (i10 + i11) & i9;
            i4 = i18;
            obj3 = obj;
        }
        if (iNumberOfTrailingZeros < 0) {
            iNumberOfTrailingZeros = ~iNumberOfTrailingZeros;
        }
        this.keys[iNumberOfTrailingZeros] = obj;
        this.values[iNumberOfTrailingZeros] = obj2;
    }

    public /* synthetic */ j21() {
        this(6);
    }
}
