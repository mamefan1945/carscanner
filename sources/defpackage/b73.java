package defpackage;

import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b73 implements Iterator {
    public final /* synthetic */ byte a = 0;
    public int b = 0;
    public final int c;
    public final /* synthetic */ Object d;

    public b73(hj3 hj3Var) {
        this.d = hj3Var;
        this.c = hj3Var.f();
    }

    @Override // java.util.Iterator
    public final boolean hasNext() {
        switch (this.a) {
            case 0:
                return this.b < this.c;
            default:
                return this.b < this.c;
        }
    }

    @Override // java.util.Iterator
    public final Object next() {
        byte b = this.a;
        Object obj = this.d;
        int i = this.c;
        switch (b) {
            case 0:
                int i2 = this.b;
                if (i2 < i) {
                    this.b = i2 + 1;
                    return Byte.valueOf(((f83) obj).e(i2));
                }
                kq0.p();
                return null;
            default:
                int i3 = this.b;
                if (i3 < i) {
                    this.b = i3 + 1;
                    return Byte.valueOf(((hj3) obj).e(i3));
                }
                kq0.p();
                return null;
        }
    }

    @Override // java.util.Iterator
    public final void remove() {
        switch (this.a) {
            case 0:
                throw new UnsupportedOperationException();
            default:
                throw new UnsupportedOperationException();
        }
    }

    public b73(f83 f83Var) {
        this.d = f83Var;
        this.c = f83Var.g();
    }
}
