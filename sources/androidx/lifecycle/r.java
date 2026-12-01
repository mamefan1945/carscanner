package androidx.lifecycle;

import java.util.HashMap;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r implements n {
    public final LifecycleObserver a;
    public final a b;

    public r(LifecycleObserver lifecycleObserver) {
        this.a = lifecycleObserver;
        c cVar = c.c;
        Class<?> cls = lifecycleObserver.getClass();
        a aVar = (a) cVar.a.get(cls);
        this.b = aVar == null ? cVar.a(cls, null) : aVar;
    }

    @Override // androidx.lifecycle.n
    public final void i(LifecycleOwner lifecycleOwner, Lifecycle.Event event) {
        HashMap map = this.b.a;
        List list = (List) map.get(event);
        LifecycleObserver lifecycleObserver = this.a;
        a.a(list, lifecycleOwner, event, lifecycleObserver);
        a.a((List) map.get(Lifecycle.Event.ON_ANY), lifecycleOwner, event, lifecycleObserver);
    }
}
