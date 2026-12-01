package defpackage;

import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class md3 extends o92 {
    public final /* synthetic */ byte b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ md3(Unsafe unsafe, byte b) {
        super(unsafe);
        this.b = b;
    }

    @Override // defpackage.o92
    public final double r(long j, Object obj) {
        byte b = this.b;
        Object obj2 = this.a;
        switch (b) {
            case 0:
                break;
        }
        return Double.longBitsToDouble(((Unsafe) obj2).getLong(obj, j));
    }

    @Override // defpackage.o92
    public final float s(long j, Object obj) {
        byte b = this.b;
        Object obj2 = this.a;
        switch (b) {
            case 0:
                break;
        }
        return Float.intBitsToFloat(((Unsafe) obj2).getInt(obj, j));
    }

    @Override // defpackage.o92
    public final void t(Object obj, long j, boolean z) {
        switch (this.b) {
            case 0:
                if (!pd3.g) {
                    pd3.d(obj, j, z ? (byte) 1 : (byte) 0);
                } else {
                    pd3.c(obj, j, z ? (byte) 1 : (byte) 0);
                }
                break;
            default:
                if (!pd3.g) {
                    pd3.d(obj, j, z ? (byte) 1 : (byte) 0);
                } else {
                    pd3.c(obj, j, z ? (byte) 1 : (byte) 0);
                }
                break;
        }
    }

    @Override // defpackage.o92
    public final void u(Object obj, long j, byte b) {
        switch (this.b) {
            case 0:
                if (!pd3.g) {
                    pd3.d(obj, j, b);
                } else {
                    pd3.c(obj, j, b);
                }
                break;
            default:
                if (!pd3.g) {
                    pd3.d(obj, j, b);
                } else {
                    pd3.c(obj, j, b);
                }
                break;
        }
    }

    @Override // defpackage.o92
    public final void v(Object obj, long j, double d) {
        byte b = this.b;
        Object obj2 = this.a;
        switch (b) {
            case 0:
                ((Unsafe) obj2).putLong(obj, j, Double.doubleToLongBits(d));
                break;
            default:
                ((Unsafe) obj2).putLong(obj, j, Double.doubleToLongBits(d));
                break;
        }
    }

    @Override // defpackage.o92
    public final void w(Object obj, long j, float f) {
        byte b = this.b;
        Object obj2 = this.a;
        switch (b) {
            case 0:
                ((Unsafe) obj2).putInt(obj, j, Float.floatToIntBits(f));
                break;
            default:
                ((Unsafe) obj2).putInt(obj, j, Float.floatToIntBits(f));
                break;
        }
    }

    @Override // defpackage.o92
    public final boolean x(long j, Object obj) {
        switch (this.b) {
            case 0:
                return pd3.g ? pd3.j(j, obj) : pd3.k(j, obj);
            default:
                return pd3.g ? pd3.j(j, obj) : pd3.k(j, obj);
        }
    }
}
