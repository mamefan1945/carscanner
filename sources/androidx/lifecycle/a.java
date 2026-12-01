package androidx.lifecycle;

import defpackage.my1;
import defpackage.oc1;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a {
    public final HashMap a = new HashMap();
    public final HashMap b;

    public a(HashMap map) {
        this.b = map;
        for (Map.Entry entry : map.entrySet()) {
            Lifecycle.Event event = (Lifecycle.Event) entry.getValue();
            List arrayList = (List) this.a.get(event);
            if (arrayList == null) {
                arrayList = new ArrayList();
                this.a.put(event, arrayList);
            }
            arrayList.add((b) entry.getKey());
        }
    }

    public static void a(List list, LifecycleOwner lifecycleOwner, Lifecycle.Event event, LifecycleObserver lifecycleObserver) {
        if (list != null) {
            for (int size = list.size() - 1; size >= 0; size--) {
                b bVar = (b) list.get(size);
                Method method = bVar.b;
                try {
                    int i = bVar.a;
                    if (i == 0) {
                        method.invoke(lifecycleObserver, null);
                    } else if (i == 1) {
                        method.invoke(lifecycleObserver, lifecycleOwner);
                    } else if (i == 2) {
                        method.invoke(lifecycleObserver, lifecycleOwner, event);
                    }
                } catch (IllegalAccessException e) {
                    my1.m(e);
                    return;
                } catch (InvocationTargetException e2) {
                    oc1.g("Failed to call observer method", e2.getCause());
                    return;
                }
            }
        }
    }
}
