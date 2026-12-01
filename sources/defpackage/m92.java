package defpackage;

import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m92 extends o92 {
    public final /* synthetic */ byte b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ m92(Unsafe unsafe, byte b) {
        super(unsafe);
        this.b = b;
    }

    @Override // defpackage.o92
    public final void a(long j, byte[] bArr, long j2, long j3) {
        switch (this.b) {
            case 0:
                throw new UnsupportedOperationException();
            default:
                throw new UnsupportedOperationException();
        }
    }

    @Override // defpackage.o92
    public final void b(byte[] bArr, long j, long j2, long j3) {
        switch (this.b) {
            case 0:
                throw new UnsupportedOperationException();
            default:
                throw new UnsupportedOperationException();
        }
    }

    @Override // defpackage.o92
    public final boolean d(long j, Object obj) {
        switch (this.b) {
            case 0:
                if (p92.h) {
                    if (p92.h(j, obj) == 0) {
                        return false;
                    }
                } else if (p92.i(j, obj) == 0) {
                    return false;
                }
                return true;
            default:
                if (p92.h) {
                    if (p92.h(j, obj) == 0) {
                        return false;
                    }
                } else if (p92.i(j, obj) == 0) {
                    return false;
                }
                return true;
        }
    }

    @Override // defpackage.o92
    public final byte e(long j) {
        switch (this.b) {
            case 0:
                throw new UnsupportedOperationException();
            default:
                throw new UnsupportedOperationException();
        }
    }

    @Override // defpackage.o92
    public final byte f(long j, Object obj) {
        switch (this.b) {
            case 0:
                return p92.h ? p92.h(j, obj) : p92.i(j, obj);
            default:
                return p92.h ? p92.h(j, obj) : p92.i(j, obj);
        }
    }

    @Override // defpackage.o92
    public final double g(long j, Object obj) {
        switch (this.b) {
            case 0:
                break;
        }
        return Double.longBitsToDouble(((Unsafe) this.a).getLong(obj, j));
    }

    @Override // defpackage.o92
    public final float h(long j, Object obj) {
        switch (this.b) {
            case 0:
                break;
        }
        return Float.intBitsToFloat(((Unsafe) this.a).getInt(obj, j));
    }

    @Override // defpackage.o92
    public final long i(long j) {
        switch (this.b) {
            case 0:
                throw new UnsupportedOperationException();
            default:
                throw new UnsupportedOperationException();
        }
    }

    @Override // defpackage.o92
    public final void k(Object obj, long j, boolean z) {
        switch (this.b) {
            case 0:
                if (!p92.h) {
                    p92.q(obj, j, z ? (byte) 1 : (byte) 0);
                } else {
                    p92.p(obj, j, z ? (byte) 1 : (byte) 0);
                }
                break;
            default:
                if (!p92.h) {
                    p92.q(obj, j, z ? (byte) 1 : (byte) 0);
                } else {
                    p92.p(obj, j, z ? (byte) 1 : (byte) 0);
                }
                break;
        }
    }

    @Override // defpackage.o92
    public final void l(long j, byte b) {
        switch (this.b) {
            case 0:
                throw new UnsupportedOperationException();
            default:
                throw new UnsupportedOperationException();
        }
    }

    @Override // defpackage.o92
    public final void m(Object obj, long j, byte b) {
        switch (this.b) {
            case 0:
                if (!p92.h) {
                    p92.q(obj, j, b);
                } else {
                    p92.p(obj, j, b);
                }
                break;
            default:
                if (!p92.h) {
                    p92.q(obj, j, b);
                } else {
                    p92.p(obj, j, b);
                }
                break;
        }
    }

    @Override // defpackage.o92
    public final void n(Object obj, long j, double d) {
        switch (this.b) {
            case 0:
                ((Unsafe) this.a).putLong(obj, j, Double.doubleToLongBits(d));
                break;
            default:
                ((Unsafe) this.a).putLong(obj, j, Double.doubleToLongBits(d));
                break;
        }
    }

    @Override // defpackage.o92
    public final void o(Object obj, long j, float f) {
        switch (this.b) {
            case 0:
                ((Unsafe) this.a).putInt(obj, j, Float.floatToIntBits(f));
                break;
            default:
                ((Unsafe) this.a).putInt(obj, j, Float.floatToIntBits(f));
                break;
        }
    }

    @Override // defpackage.o92
    public final boolean q() {
        switch (this.b) {
        }
        return false;
    }
}
