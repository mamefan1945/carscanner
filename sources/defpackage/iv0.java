package defpackage;

import java.util.ConcurrentModificationException;
import java.util.Iterator;
import kotlin.jvm.internal.markers.KMappedMarker;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class iv0 implements Iterator, KMappedMarker {
    public final kv0 a;
    public int b;
    public int c = -1;
    public int d;
    public final /* synthetic */ byte e;

    public iv0(kv0 kv0Var, byte b) {
        this.e = b;
        this.a = kv0Var;
        this.d = kv0Var.h;
        c();
    }

    public final void b() {
        if (this.a.h != this.d) {
            throw new ConcurrentModificationException();
        }
    }

    public final void c() {
        while (true) {
            int i = this.b;
            kv0 kv0Var = this.a;
            if (i >= kv0Var.f || kv0Var.c[i] >= 0) {
                return;
            } else {
                this.b = i + 1;
            }
        }
    }

    @Override // java.util.Iterator
    public final boolean hasNext() {
        return this.b < this.a.f;
    }

    @Override // java.util.Iterator
    public final Object next() {
        byte b = this.e;
        kv0 kv0Var = this.a;
        switch (b) {
            case 0:
                b();
                int i = this.b;
                if (i >= kv0Var.f) {
                    kq0.p();
                    return null;
                }
                this.b = i + 1;
                this.c = i;
                jv0 jv0Var = new jv0(kv0Var, i);
                c();
                return jv0Var;
            case 1:
                b();
                int i2 = this.b;
                if (i2 >= kv0Var.f) {
                    kq0.p();
                    return null;
                }
                this.b = i2 + 1;
                this.c = i2;
                Object obj = kv0Var.a[i2];
                c();
                return obj;
            default:
                b();
                int i3 = this.b;
                if (i3 >= kv0Var.f) {
                    kq0.p();
                    return null;
                }
                this.b = i3 + 1;
                this.c = i3;
                Object[] objArr = kv0Var.b;
                objArr.getClass();
                Object obj2 = objArr[this.c];
                c();
                return obj2;
        }
    }

    @Override // java.util.Iterator
    public final void remove() {
        b();
        if (this.c == -1) {
            my1.k("Call next() before removing element from the iterator.");
            return;
        }
        kv0 kv0Var = this.a;
        kv0Var.c();
        kv0Var.k(this.c);
        this.c = -1;
        this.d = kv0Var.h;
    }
}
