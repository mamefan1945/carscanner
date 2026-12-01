package androidx.navigation;

import defpackage.b2;
import defpackage.im0;
import defpackage.jj1;
import defpackage.my1;
import defpackage.t31;
import defpackage.wv0;
import defpackage.z51;
import java.util.LinkedHashMap;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class NavigatorProvider {
    public static final z51 Companion = new z51();
    public static final LinkedHashMap b = new LinkedHashMap();
    public final LinkedHashMap a = new LinkedHashMap();

    public Navigator<? extends NavDestination> addNavigator(String str, Navigator<? extends NavDestination> navigator) {
        str.getClass();
        navigator.getClass();
        Companion.getClass();
        if (str.length() <= 0) {
            jj1.h("navigator name cannot be an empty string");
            return null;
        }
        LinkedHashMap linkedHashMap = this.a;
        Navigator navigator2 = (Navigator) linkedHashMap.get(str);
        if (im0.c(navigator2, navigator)) {
            return navigator;
        }
        if (navigator2 != null && navigator2.isAttached()) {
            t31.c("Navigator ", navigator, " is replacing an already attached ", navigator2);
            return null;
        }
        if (!navigator.isAttached()) {
            return (Navigator) linkedHashMap.put(str, navigator);
        }
        t31.f(navigator, "Navigator ", " is already attached to another NavController");
        return null;
    }

    public <T extends Navigator<?>> T getNavigator(String str) {
        str.getClass();
        Companion.getClass();
        if (str.length() <= 0) {
            jj1.h("navigator name cannot be an empty string");
            return null;
        }
        T t = (T) this.a.get(str);
        if (t != null) {
            return t;
        }
        my1.k(b2.q("Could not find Navigator with name \"", str, "\". You must call NavController.addNavigator() for each navigation type."));
        return null;
    }

    public final Map<String, Navigator<? extends NavDestination>> getNavigators() {
        return wv0.E(this.a);
    }

    public final <T extends Navigator<?>> T getNavigator(Class<T> cls) {
        cls.getClass();
        Companion.getClass();
        return (T) getNavigator(z51.a(cls));
    }

    public final Navigator<? extends NavDestination> addNavigator(Navigator<? extends NavDestination> navigator) {
        navigator.getClass();
        z51 z51Var = Companion;
        Class<?> cls = navigator.getClass();
        z51Var.getClass();
        return addNavigator(z51.a(cls), navigator);
    }
}
