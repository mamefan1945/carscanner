package androidx.lifecycle;

import android.os.Bundle;
import androidx.savedstate.SavedStateRegistry;
import defpackage.b2;
import defpackage.cj1;
import defpackage.gq1;
import defpackage.hq1;
import defpackage.ia3;
import defpackage.iq1;
import defpackage.jj1;
import defpackage.jq1;
import defpackage.kt1;
import defpackage.p5;
import defpackage.z40;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.Map;
import java.util.Set;
import kotlinx.coroutines.flow.MutableStateFlow;
import kotlinx.coroutines.flow.StateFlow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SavedStateHandle {
    public static final gq1 Companion = new gq1();
    public final LinkedHashMap a;
    public final iq1 b;

    public SavedStateHandle() {
        this.a = new LinkedHashMap();
        z40 z40Var = z40.INSTANCE;
        z40Var.getClass();
        this.b = new iq1(z40Var);
    }

    public static final SavedStateHandle createHandle(Bundle bundle, Bundle bundle2) {
        Companion.getClass();
        return gq1.a(bundle, bundle2);
    }

    public final hq1 a(String str, boolean z, Object obj) {
        hq1 hq1Var;
        iq1 iq1Var = this.b;
        LinkedHashMap linkedHashMap = iq1Var.d;
        LinkedHashMap linkedHashMap2 = iq1Var.a;
        if (linkedHashMap.containsKey(str)) {
            p5.i(b2.q("StateFlow and LiveData are mutually exclusive for the same key. Please use either 'getMutableStateFlow' or 'getLiveData' for key '", str, "', but not both."));
            return null;
        }
        LinkedHashMap linkedHashMap3 = this.a;
        Object obj2 = linkedHashMap3.get(str);
        if (obj2 == null) {
            if (linkedHashMap2.containsKey(str)) {
                hq1Var = new hq1(linkedHashMap2.get(str));
                hq1Var.l = str;
                hq1Var.m = this;
            } else if (z) {
                linkedHashMap2.put(str, obj);
                hq1Var = new hq1(obj);
                hq1Var.l = str;
                hq1Var.m = this;
            } else {
                hq1Var = new hq1();
                hq1Var.l = str;
                hq1Var.m = this;
            }
            obj2 = hq1Var;
            linkedHashMap3.put(str, obj2);
        }
        return (hq1) obj2;
    }

    public final void clearSavedStateProvider(String str) {
        str.getClass();
        iq1 iq1Var = this.b;
        iq1Var.getClass();
        iq1Var.b.remove(str);
    }

    public final boolean contains(String str) {
        str.getClass();
        iq1 iq1Var = this.b;
        iq1Var.getClass();
        return iq1Var.a.containsKey(str);
    }

    public final <T> T get(String str) {
        T t;
        str.getClass();
        iq1 iq1Var = this.b;
        iq1Var.getClass();
        LinkedHashMap linkedHashMap = iq1Var.a;
        LinkedHashMap linkedHashMap2 = iq1Var.d;
        try {
            MutableStateFlow mutableStateFlow = (MutableStateFlow) linkedHashMap2.get(str);
            if (mutableStateFlow != null && (t = (T) mutableStateFlow.getValue()) != null) {
                return t;
            }
            return (T) linkedHashMap.get(str);
        } catch (ClassCastException unused) {
            linkedHashMap.remove(str);
            iq1Var.c.remove(str);
            linkedHashMap2.remove(str);
            return null;
        }
    }

    public final <T> MutableLiveData<T> getLiveData(String str) {
        str.getClass();
        return a(str, false, null);
    }

    public final <T> MutableStateFlow<T> getMutableStateFlow(String str, T t) {
        str.getClass();
        if (!this.a.containsKey(str)) {
            return this.b.a(str, t);
        }
        p5.i(b2.q("StateFlow and LiveData are mutually exclusive for the same key. Please use either 'getMutableStateFlow' or 'getLiveData' for key '", str, "', but not both."));
        return null;
    }

    public final <T> StateFlow<T> getStateFlow(String str, T t) {
        str.getClass();
        iq1 iq1Var = this.b;
        if (iq1Var.d.containsKey(str)) {
            return new cj1(iq1Var.a(str, t));
        }
        LinkedHashMap linkedHashMap = iq1Var.a;
        LinkedHashMap linkedHashMap2 = iq1Var.c;
        Object objA = linkedHashMap2.get(str);
        if (objA == null) {
            if (!linkedHashMap.containsKey(str)) {
                linkedHashMap.put(str, t);
            }
            objA = ia3.a(linkedHashMap.get(str));
            linkedHashMap2.put(str, objA);
        }
        return new cj1((MutableStateFlow) objA);
    }

    public final Set<String> keys() {
        iq1 iq1Var = this.b;
        return kt1.A(kt1.A(iq1Var.a.keySet(), iq1Var.b.keySet()), this.a.keySet());
    }

    public final <T> T remove(String str) {
        str.getClass();
        iq1 iq1Var = this.b;
        T t = (T) iq1Var.a.remove(str);
        iq1Var.c.remove(str);
        iq1Var.d.remove(str);
        hq1 hq1Var = (hq1) this.a.remove(str);
        if (hq1Var != null) {
            hq1Var.m = null;
        }
        return t;
    }

    public final SavedStateRegistry.SavedStateProvider savedStateProvider() {
        return this.b.e;
    }

    public final <T> void set(String str, T t) {
        Object obj;
        str.getClass();
        Companion.getClass();
        if (t != null) {
            ArrayList arrayList = jq1.a;
            if (arrayList == null || !arrayList.isEmpty()) {
                int size = arrayList.size();
                int i = 0;
                do {
                    if (i < size) {
                        obj = arrayList.get(i);
                        i++;
                    }
                } while (!((Class) obj).isInstance(t));
            }
            jj1.l(t.getClass(), "Can't put value with type ", " into saved state");
            return;
        }
        ArrayList arrayList2 = jq1.a;
        Object obj2 = this.a.get(str);
        MutableLiveData mutableLiveData = obj2 instanceof MutableLiveData ? (MutableLiveData) obj2 : null;
        if (mutableLiveData != null) {
            mutableLiveData.setValue(t);
        }
        this.b.b(str, t);
    }

    public final void setSavedStateProvider(String str, SavedStateRegistry.SavedStateProvider savedStateProvider) {
        str.getClass();
        savedStateProvider.getClass();
        iq1 iq1Var = this.b;
        iq1Var.getClass();
        iq1Var.b.put(str, savedStateProvider);
    }

    public final <T> MutableLiveData<T> getLiveData(String str, T t) {
        str.getClass();
        return a(str, true, t);
    }

    public SavedStateHandle(Map<String, ? extends Object> map) {
        map.getClass();
        this.a = new LinkedHashMap();
        this.b = new iq1(map);
    }
}
