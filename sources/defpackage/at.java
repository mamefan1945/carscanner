package defpackage;

import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.a;
import kotlin.coroutines.b;
import kotlin.coroutines.e;
import kotlin.coroutines.g;
import kotlin.coroutines.h;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class at extends a implements e {
    public static final zs Key = new zs(e.Key, new v2(4));

    public at() {
        super(e.Key);
    }

    public void F(CoroutineContext coroutineContext, Runnable runnable) {
        pz.b(this, coroutineContext, runnable);
    }

    public boolean G(CoroutineContext coroutineContext) {
        return !(this instanceof r82);
    }

    public at H(int i) {
        uy1.b(i);
        return new as0(this, i);
    }

    public abstract void dispatch(CoroutineContext coroutineContext, Runnable runnable);

    @Override // kotlin.coroutines.a, kotlin.coroutines.CoroutineContext
    public final g get(CoroutineContext.Key key) {
        g gVar;
        key.getClass();
        if (!(key instanceof b)) {
            if (e.Key == key) {
                return this;
            }
            return null;
        }
        b bVar = (b) key;
        CoroutineContext.Key key2 = this.a;
        key2.getClass();
        if ((key2 == bVar || bVar.b == key2) && (gVar = (g) bVar.a.invoke(this)) != null) {
            return gVar;
        }
        return null;
    }

    @Override // kotlin.coroutines.a, kotlin.coroutines.CoroutineContext
    public final CoroutineContext minusKey(CoroutineContext.Key key) {
        key.getClass();
        if (!(key instanceof b)) {
            return e.Key == key ? h.INSTANCE : this;
        }
        b bVar = (b) key;
        CoroutineContext.Key key2 = this.a;
        key2.getClass();
        return ((key2 == bVar || bVar.b == key2) && ((g) bVar.a.invoke(this)) != null) ? h.INSTANCE : this;
    }

    public String toString() {
        return getClass().getSimpleName() + '@' + gw.f(this);
    }
}
