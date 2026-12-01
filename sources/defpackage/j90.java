package defpackage;

import java.util.Iterator;
import kotlin.jvm.internal.markers.KMappedMarker;
import kotlin.sequences.Sequence;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class j90 implements Iterator, KMappedMarker {
    public final Iterator b;
    public Object d;
    public final /* synthetic */ Sequence e;
    public final /* synthetic */ byte a = 1;
    public int c = -1;

    public j90(zx zxVar) {
        this.e = zxVar;
        this.b = new r42((a12) zxVar.b);
    }

    public void b() {
        Object next;
        zx zxVar = (zx) this.e;
        do {
            Iterator it = this.b;
            if (!it.hasNext()) {
                this.c = 0;
                return;
            }
            next = it.next();
        } while (((Boolean) ((vs1) zxVar.c).invoke(next)).booleanValue());
        this.d = next;
        this.c = 1;
    }

    public void c() {
        Iterator it = this.b;
        if (it.hasNext()) {
            Object next = it.next();
            if (((Boolean) ((a12) this.e).c.invoke(next)).booleanValue()) {
                this.c = 1;
                this.d = next;
                return;
            }
        }
        this.c = 0;
    }

    @Override // java.util.Iterator
    public final boolean hasNext() {
        switch (this.a) {
            case 0:
                if (this.c == -1) {
                    b();
                }
                return this.c == 1;
            default:
                if (this.c == -1) {
                    c();
                }
                return this.c == 1;
        }
    }

    @Override // java.util.Iterator
    public final Object next() {
        switch (this.a) {
            case 0:
                if (this.c == -1) {
                    b();
                }
                if (this.c == 0) {
                    kq0.p();
                    return null;
                }
                Object obj = this.d;
                this.d = null;
                this.c = -1;
                return obj;
            default:
                if (this.c == -1) {
                    c();
                }
                if (this.c == 0) {
                    kq0.p();
                    return null;
                }
                Object obj2 = this.d;
                this.d = null;
                this.c = -1;
                return obj2;
        }
    }

    @Override // java.util.Iterator
    public final void remove() {
        switch (this.a) {
            case 0:
                throw new UnsupportedOperationException("Operation is not supported for read-only collection");
            default:
                throw new UnsupportedOperationException("Operation is not supported for read-only collection");
        }
    }

    public j90(a12 a12Var) {
        this.e = a12Var;
        this.b = a12Var.b.iterator();
    }
}
