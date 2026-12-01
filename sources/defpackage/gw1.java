package defpackage;

import com.google.crypto.tink.shaded.protobuf.f3;
import java.util.Iterator;
import java.util.List;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gw1 implements Iterator {
    public int a;
    public Iterator b;
    public final /* synthetic */ f3 c;

    public gw1(f3 f3Var) {
        this.c = f3Var;
        this.a = f3Var.a.size();
    }

    public final Iterator b() {
        Iterator it = this.b;
        if (it != null) {
            return it;
        }
        Iterator it2 = this.c.e.entrySet().iterator();
        this.b = it2;
        return it2;
    }

    @Override // java.util.Iterator
    public final boolean hasNext() {
        int i = this.a;
        return (i > 0 && i <= this.c.a.size()) || b().hasNext();
    }

    @Override // java.util.Iterator
    public final Object next() {
        if (b().hasNext()) {
            return (Map.Entry) b().next();
        }
        List list = this.c.a;
        int i = this.a - 1;
        this.a = i;
        return (Map.Entry) list.get(i);
    }

    @Override // java.util.Iterator
    public final void remove() {
        throw new UnsupportedOperationException();
    }
}
