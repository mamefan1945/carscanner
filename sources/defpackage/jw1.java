package defpackage;

import com.google.crypto.tink.shaded.protobuf.f3;
import java.util.AbstractMap;
import java.util.Iterator;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jw1 implements Iterator {
    public final /* synthetic */ byte a;
    public int b = -1;
    public boolean c;
    public Iterator d;
    public final /* synthetic */ AbstractMap e;

    public /* synthetic */ jw1(AbstractMap abstractMap, byte b) {
        this.a = b;
        this.e = abstractMap;
    }

    public Iterator b() {
        Iterator it = this.d;
        if (it != null) {
            return it;
        }
        Iterator it2 = ((f3) this.e).b.entrySet().iterator();
        this.d = it2;
        return it2;
    }

    public Iterator c() {
        Iterator it = this.d;
        if (it != null) {
            return it;
        }
        Iterator it2 = ((dl3) this.e).c.entrySet().iterator();
        this.d = it2;
        return it2;
    }

    @Override // java.util.Iterator
    public final boolean hasNext() {
        byte b = this.a;
        AbstractMap abstractMap = this.e;
        switch (b) {
            case 0:
                f3 f3Var = (f3) abstractMap;
                if (this.b + 1 >= f3Var.a.size()) {
                    return !f3Var.b.isEmpty() && b().hasNext();
                }
                return true;
            default:
                dl3 dl3Var = (dl3) abstractMap;
                if (this.b + 1 >= dl3Var.b) {
                    return !dl3Var.c.isEmpty() && c().hasNext();
                }
                return true;
        }
    }

    @Override // java.util.Iterator
    public final Object next() {
        byte b = this.a;
        AbstractMap abstractMap = this.e;
        switch (b) {
            case 0:
                this.c = true;
                int i = this.b + 1;
                this.b = i;
                f3 f3Var = (f3) abstractMap;
                return i < f3Var.a.size() ? (Map.Entry) f3Var.a.get(this.b) : (Map.Entry) b().next();
            default:
                this.c = true;
                int i2 = this.b + 1;
                this.b = i2;
                dl3 dl3Var = (dl3) abstractMap;
                return i2 < dl3Var.b ? (el3) dl3Var.a[i2] : (Map.Entry) c().next();
        }
    }

    @Override // java.util.Iterator
    public final void remove() {
        byte b = this.a;
        AbstractMap abstractMap = this.e;
        switch (b) {
            case 0:
                f3 f3Var = (f3) abstractMap;
                if (!this.c) {
                    my1.k("remove() was called before next()");
                } else {
                    this.c = false;
                    int i = f3.g;
                    f3Var.b();
                    if (this.b >= f3Var.a.size()) {
                        b().remove();
                    } else {
                        int i2 = this.b;
                        this.b = i2 - 1;
                        f3Var.g(i2);
                    }
                }
                break;
            default:
                if (!this.c) {
                    my1.k("remove() was called before next()");
                } else {
                    this.c = false;
                    dl3 dl3Var = (dl3) abstractMap;
                    int i3 = dl3.g;
                    dl3Var.g();
                    int i4 = this.b;
                    if (i4 >= dl3Var.b) {
                        c().remove();
                    } else {
                        this.b = i4 - 1;
                        dl3Var.e(i4);
                    }
                }
                break;
        }
    }
}
