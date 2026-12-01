package defpackage;

import androidx.tracing.Trace;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class p91 {
    public int _capacity;
    public int _size;
    public Object[] elements;
    public int head;
    public long[] metadata;
    public long[] nodes;
    public int tail;

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r14v0 */
    /* JADX WARN: Type inference failed for: r14v1, types: [int] */
    /* JADX WARN: Type inference failed for: r14v3 */
    /* JADX WARN: Type inference failed for: r15v4, types: [int] */
    /* JADX WARN: Type inference failed for: r16v0 */
    /* JADX WARN: Type inference failed for: r16v1, types: [int] */
    /* JADX WARN: Type inference failed for: r16v10 */
    /* JADX WARN: Type inference failed for: r19v0 */
    /* JADX WARN: Type inference failed for: r19v1, types: [int] */
    /* JADX WARN: Type inference failed for: r19v3 */
    public final boolean equals(Object obj) {
        boolean z;
        boolean z2;
        boolean z3;
        int i;
        long j;
        int iNumberOfTrailingZeros;
        boolean z4 = true;
        if (obj == this) {
            return true;
        }
        boolean z5 = false;
        if (!(obj instanceof p91)) {
            return false;
        }
        p91 p91Var = (p91) obj;
        if (p91Var._size != this._size) {
            return false;
        }
        Object[] objArr = this.elements;
        long[] jArr = this.metadata;
        int length = jArr.length - 2;
        if (length < 0) {
            return true;
        }
        int i2 = 0;
        while (true) {
            long j2 = jArr[i2];
            long j3 = -9187201950435737472L;
            if ((((~j2) << 7) & j2 & (-9187201950435737472L)) != -9187201950435737472L) {
                int i3 = 8;
                int i4 = 8 - ((~(i2 - length)) >>> 31);
                for (?? r14 = z5; r14 < i4; r14++) {
                    if ((255 & j2) < 128) {
                        Object obj2 = objArr[(i2 << 3) + r14];
                        int iHashCode = (obj2 != null ? obj2.hashCode() : z5) * wq1.MurmurHashC1;
                        int i5 = iHashCode ^ (iHashCode << 16);
                        int i6 = i5 & Trace.MAX_TRACE_LABEL_LENGTH;
                        z3 = z5;
                        int i7 = p91Var._capacity;
                        int i8 = (i5 >>> 7) & i7;
                        ?? r19 = z3;
                        while (true) {
                            long[] jArr2 = p91Var.metadata;
                            int i9 = i8 >> 3;
                            j = j3;
                            int i10 = (i8 & 7) << 3;
                            long j4 = (jArr2[i9] >>> i10) | ((jArr2[i9 + 1] << (64 - i10)) & ((-i10) >> 63));
                            i = i3;
                            long j5 = j4 ^ (((long) i6) * wq1.BitmaskLsb);
                            for (long j6 = (~j5) & (j5 - wq1.BitmaskLsb) & j; j6 != 0; j6 &= j6 - 1) {
                                iNumberOfTrailingZeros = (i8 + (Long.numberOfTrailingZeros(j6) >> 3)) & i7;
                                if (im0.c(p91Var.elements[iNumberOfTrailingZeros], obj2)) {
                                    break;
                                }
                            }
                            if ((j4 & ((~j4) << 6) & j) != 0) {
                                iNumberOfTrailingZeros = -1;
                                break;
                            }
                            int i11 = r19 + 8;
                            i8 = (i8 + i11) & i7;
                            i3 = i;
                            j3 = j;
                            r19 = i11;
                        }
                        if (iNumberOfTrailingZeros < 0) {
                            return z3;
                        }
                    } else {
                        z3 = z5;
                        i = i3;
                        j = j3;
                    }
                    j2 >>= i;
                    i3 = i;
                    z4 = z4;
                    z5 = z3;
                    j3 = j;
                }
                z = z4;
                z2 = z5;
                if (i4 != i3) {
                    return z;
                }
            } else {
                z = z4;
                z2 = z5;
            }
            if (i2 == length) {
                return z;
            }
            i2++;
            z4 = z;
            z5 = z2;
        }
    }

    public final int hashCode() {
        int iHashCode = (this._capacity * 31) + this._size;
        Object[] objArr = this.elements;
        long[] jArr = this.metadata;
        int length = jArr.length - 2;
        if (length >= 0) {
            int i = 0;
            while (true) {
                long j = jArr[i];
                if ((((~j) << 7) & j & (-9187201950435737472L)) != -9187201950435737472L) {
                    int i2 = 8 - ((~(i - length)) >>> 31);
                    for (int i3 = 0; i3 < i2; i3++) {
                        if ((255 & j) < 128) {
                            Object obj = objArr[(i << 3) + i3];
                            if (!im0.c(obj, this)) {
                                iHashCode += obj != null ? obj.hashCode() : 0;
                            }
                        }
                        j >>= 8;
                    }
                    if (i2 != 8) {
                        return iHashCode;
                    }
                }
                if (i != length) {
                    i++;
                }
            }
        }
        return iHashCode;
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("[");
        Object[] objArr = this.elements;
        long[] jArr = this.nodes;
        int i = this.tail;
        int i2 = 0;
        while (i != Integer.MAX_VALUE) {
            int i3 = (int) ((jArr[i] >> 31) & hv1.NodeLinkMask);
            Object obj = objArr[i];
            if (i2 != 0) {
                sb.append((CharSequence) ", ");
            }
            if (i2 == -1) {
                sb.append((CharSequence) "...");
                break;
            }
            sb.append((CharSequence) (obj == this ? "(this)" : String.valueOf(obj)));
            i2++;
            i = i3;
        }
        sb.append((CharSequence) "]");
        return sb.toString();
    }
}
