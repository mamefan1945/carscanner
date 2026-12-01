package defpackage;

import java.util.ConcurrentModificationException;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class js0 implements Iterator {
    public ls0 a;
    public ls0 b = null;
    public int c;
    public final /* synthetic */ ms0 d;
    public final /* synthetic */ byte e;

    public js0(ms0 ms0Var, byte b) {
        this.e = b;
        this.d = ms0Var;
        this.a = ms0Var.f.d;
        this.c = ms0Var.e;
    }

    public final ls0 b() {
        ls0 ls0Var = this.a;
        ms0 ms0Var = this.d;
        if (ls0Var == ms0Var.f) {
            kq0.p();
            return null;
        }
        if (ms0Var.e != this.c) {
            throw new ConcurrentModificationException();
        }
        this.a = ls0Var.d;
        this.b = ls0Var;
        return ls0Var;
    }

    @Override // java.util.Iterator
    public final boolean hasNext() {
        return this.a != this.d.f;
    }

    @Override // java.util.Iterator
    public final Object next() {
        switch (this.e) {
            case 0:
                return b();
            default:
                return b().f;
        }
    }

    @Override // java.util.Iterator
    public final void remove() {
        ls0 ls0Var = this.b;
        if (ls0Var == null) {
            throw new IllegalStateException();
        }
        ms0 ms0Var = this.d;
        ms0Var.c(ls0Var, true);
        this.b = null;
        this.c = ms0Var.e;
    }
}
