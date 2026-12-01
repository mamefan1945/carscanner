package androidx.lifecycle;

import defpackage.pj1;
import defpackage.px2;
import defpackage.uo;
import defpackage.wv0;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.Map;
import java.util.Set;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ViewModelStore {
    public final LinkedHashMap a = new LinkedHashMap();

    public final void clear() {
        LinkedHashMap linkedHashMap = this.a;
        Map mapE = wv0.E(linkedHashMap);
        linkedHashMap.clear();
        Iterator it = mapE.values().iterator();
        while (it.hasNext()) {
            ((ViewModel) it.next()).a();
        }
    }

    public final ViewModel get(Object obj) {
        return (ViewModel) this.a.get(obj);
    }

    public final <T extends ViewModel> T getOrPut(Object obj, Function0<? extends T> function0) {
        function0.getClass();
        LinkedHashMap linkedHashMap = this.a;
        Object objInvoke = linkedHashMap.get(obj);
        if (objInvoke == null) {
            objInvoke = function0.invoke();
            linkedHashMap.put(obj, objInvoke);
        }
        objInvoke.getClass();
        return (T) objInvoke;
    }

    public final Set<Object> keys() {
        return uo.a0(this.a.keySet());
    }

    public final void put(Object obj, ViewModel viewModel) {
        viewModel.getClass();
        ViewModel viewModel2 = (ViewModel) this.a.put(obj, viewModel);
        if (viewModel2 != null) {
            viewModel2.a();
        }
    }

    public final String toString() {
        String simpleName = pj1.a(getClass()).getSimpleName();
        if (simpleName == null) {
            simpleName = "ViewModelStore";
        }
        int iHashCode = hashCode();
        px2.e(16);
        String string = Integer.toString(iHashCode, 16);
        string.getClass();
        return simpleName + "@" + string + "(keys=" + keys() + ")";
    }
}
