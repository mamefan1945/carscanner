package defpackage;

import java.util.AbstractList;
import java.util.ConcurrentModificationException;
import java.util.ListIterator;
import kotlin.jvm.internal.markers.KMappedMarker;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ns0 implements ListIterator, KMappedMarker {
    public int b;
    public int d;
    public final z e;
    public final /* synthetic */ byte a = 0;
    public int c = -1;

    public ns0(ps0 ps0Var, int i) {
        this.e = ps0Var;
        this.b = i;
        this.d = ((AbstractList) ps0Var).modCount;
    }

    @Override // java.util.ListIterator
    public final void add(Object obj) {
        byte b = this.a;
        z zVar = this.e;
        switch (b) {
            case 0:
                b();
                os0 os0Var = (os0) zVar;
                int i = this.b;
                this.b = i + 1;
                os0Var.add(i, obj);
                this.c = -1;
                this.d = ((AbstractList) os0Var).modCount;
                break;
            default:
                c();
                ps0 ps0Var = (ps0) zVar;
                int i2 = this.b;
                this.b = i2 + 1;
                ps0Var.add(i2, obj);
                this.c = -1;
                this.d = ((AbstractList) ps0Var).modCount;
                break;
        }
    }

    public void b() {
        if (((AbstractList) ((os0) this.e).e).modCount != this.d) {
            throw new ConcurrentModificationException();
        }
    }

    public void c() {
        if (((AbstractList) ((ps0) this.e)).modCount != this.d) {
            throw new ConcurrentModificationException();
        }
    }

    @Override // java.util.ListIterator, java.util.Iterator
    public final boolean hasNext() {
        byte b = this.a;
        z zVar = this.e;
        switch (b) {
            case 0:
                return this.b < ((os0) zVar).c;
            default:
                return this.b < ((ps0) zVar).b;
        }
    }

    @Override // java.util.ListIterator
    public final boolean hasPrevious() {
        switch (this.a) {
            case 0:
                return this.b > 0;
            default:
                return this.b > 0;
        }
    }

    @Override // java.util.ListIterator, java.util.Iterator
    public final Object next() {
        byte b = this.a;
        z zVar = this.e;
        switch (b) {
            case 0:
                b();
                int i = this.b;
                os0 os0Var = (os0) zVar;
                if (i >= os0Var.c) {
                    kq0.p();
                    return null;
                }
                this.b = i + 1;
                this.c = i;
                return os0Var.a[os0Var.b + i];
            default:
                c();
                int i2 = this.b;
                ps0 ps0Var = (ps0) zVar;
                if (i2 >= ps0Var.b) {
                    kq0.p();
                    return null;
                }
                this.b = i2 + 1;
                this.c = i2;
                return ps0Var.a[i2];
        }
    }

    @Override // java.util.ListIterator
    public final int nextIndex() {
        switch (this.a) {
            case 0:
                break;
        }
        return this.b;
    }

    @Override // java.util.ListIterator
    public final Object previous() {
        byte b = this.a;
        z zVar = this.e;
        switch (b) {
            case 0:
                b();
                int i = this.b;
                if (i <= 0) {
                    kq0.p();
                    return null;
                }
                int i2 = i - 1;
                this.b = i2;
                this.c = i2;
                os0 os0Var = (os0) zVar;
                return os0Var.a[os0Var.b + i2];
            default:
                c();
                int i3 = this.b;
                if (i3 <= 0) {
                    kq0.p();
                    return null;
                }
                int i4 = i3 - 1;
                this.b = i4;
                this.c = i4;
                return ((ps0) zVar).a[i4];
        }
    }

    @Override // java.util.ListIterator
    public final int previousIndex() {
        int i;
        switch (this.a) {
            case 0:
                i = this.b;
                break;
            default:
                i = this.b;
                break;
        }
        return i - 1;
    }

    @Override // java.util.ListIterator, java.util.Iterator
    public final void remove() {
        byte b = this.a;
        z zVar = this.e;
        switch (b) {
            case 0:
                os0 os0Var = (os0) zVar;
                b();
                int i = this.c;
                if (i == -1) {
                    my1.k("Call next() or previous() before removing element from the iterator.");
                } else {
                    os0Var.e(i);
                    this.b = this.c;
                    this.c = -1;
                    this.d = ((AbstractList) os0Var).modCount;
                }
                break;
            default:
                ps0 ps0Var = (ps0) zVar;
                c();
                int i2 = this.c;
                if (i2 == -1) {
                    my1.k("Call next() or previous() before removing element from the iterator.");
                } else {
                    ps0Var.e(i2);
                    this.b = this.c;
                    this.c = -1;
                    this.d = ((AbstractList) ps0Var).modCount;
                }
                break;
        }
    }

    @Override // java.util.ListIterator
    public final void set(Object obj) {
        byte b = this.a;
        z zVar = this.e;
        switch (b) {
            case 0:
                b();
                int i = this.c;
                if (i == -1) {
                    my1.k("Call next() or previous() before replacing element from the iterator.");
                } else {
                    ((os0) zVar).set(i, obj);
                }
                break;
            default:
                c();
                int i2 = this.c;
                if (i2 == -1) {
                    my1.k("Call next() or previous() before replacing element from the iterator.");
                } else {
                    ((ps0) zVar).set(i2, obj);
                }
                break;
        }
    }

    public ns0(os0 os0Var, int i) {
        this.e = os0Var;
        this.b = i;
        this.d = ((AbstractList) os0Var).modCount;
    }
}
