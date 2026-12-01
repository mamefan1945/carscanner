package androidx.navigation;

import android.app.Application;
import android.os.Bundle;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleOwner;
import androidx.lifecycle.SavedStateHandle;
import androidx.lifecycle.ViewModelProvider;
import androidx.lifecycle.ViewModelStore;
import androidx.lifecycle.ViewModelStoreOwner;
import androidx.lifecycle.c0;
import androidx.lifecycle.h;
import androidx.lifecycle.viewmodel.CreationExtras;
import androidx.lifecycle.viewmodel.c;
import androidx.lifecycle.y;
import androidx.navigation.internal.NavContext;
import androidx.savedstate.SavedStateRegistry;
import defpackage.ah2;
import defpackage.im0;
import defpackage.j02;
import defpackage.k31;
import defpackage.my1;
import defpackage.n41;
import defpackage.ob;
import defpackage.qw;
import defpackage.t21;
import defpackage.tq1;
import defpackage.v21;
import defpackage.z40;
import defpackage.z91;
import java.util.Arrays;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.Set;
import java.util.UUID;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class NavBackStackEntry implements LifecycleOwner, ViewModelStoreOwner, h, tq1 {
    public static final t21 Companion = new t21();
    public final NavContext a;
    public NavDestination b;
    public final Bundle c;
    public Lifecycle.State d;
    public final n41 e;
    public final String f;
    public final Bundle g;
    public final v21 h;
    public final j02 i;

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public NavBackStackEntry(NavBackStackEntry navBackStackEntry, Bundle bundle) {
        this(navBackStackEntry.a, navBackStackEntry.b, bundle, navBackStackEntry.d, navBackStackEntry.e, navBackStackEntry.f, navBackStackEntry.g);
        navBackStackEntry.getClass();
        v21 v21Var = this.h;
        Lifecycle.State state = navBackStackEntry.d;
        v21Var.getClass();
        state.getClass();
        v21Var.d = state;
        v21 v21Var2 = this.h;
        Lifecycle.State maxLifecycle = navBackStackEntry.getMaxLifecycle();
        v21Var2.getClass();
        maxLifecycle.getClass();
        v21Var2.k = maxLifecycle;
        v21Var2.a();
    }

    public final boolean equals(Object obj) {
        Set<String> setKeySet;
        if (obj != null && (obj instanceof NavBackStackEntry)) {
            NavBackStackEntry navBackStackEntry = (NavBackStackEntry) obj;
            Bundle bundle = navBackStackEntry.c;
            if (im0.c(this.f, navBackStackEntry.f) && im0.c(this.b, navBackStackEntry.b) && im0.c(getLifecycle(), navBackStackEntry.getLifecycle()) && im0.c(getSavedStateRegistry(), navBackStackEntry.getSavedStateRegistry())) {
                Bundle bundle2 = this.c;
                if (im0.c(bundle2, bundle)) {
                    return true;
                }
                if (bundle2 != null && (setKeySet = bundle2.keySet()) != null) {
                    if (setKeySet.isEmpty()) {
                        return true;
                    }
                    for (String str : setKeySet) {
                        if (!im0.c(bundle2.get(str), bundle != null ? bundle.get(str) : null)) {
                        }
                    }
                    return true;
                }
            }
        }
        return false;
    }

    public final Bundle getArguments() {
        Bundle bundle = this.h.c;
        if (bundle == null) {
            return null;
        }
        z40.INSTANCE.getClass();
        Bundle bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
        bundleA.putAll(bundle);
        return bundleA;
    }

    @Override // androidx.lifecycle.h
    public CreationExtras getDefaultViewModelCreationExtras() {
        Bundle bundleA;
        v21 v21Var = this.h;
        v21Var.getClass();
        c cVar = new c(0);
        CreationExtras.Key<tq1> key = y.SAVED_STATE_REGISTRY_OWNER_KEY;
        NavBackStackEntry navBackStackEntry = v21Var.a;
        cVar.a(key, navBackStackEntry);
        cVar.a(y.VIEW_MODEL_STORE_OWNER_KEY, navBackStackEntry);
        Bundle bundle = v21Var.c;
        if (bundle == null) {
            bundleA = null;
        } else {
            z40.INSTANCE.getClass();
            bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
            bundleA.putAll(bundle);
        }
        if (bundleA != null) {
            cVar.a(y.DEFAULT_ARGS_KEY, bundleA);
        }
        NavContext navContext = this.a;
        Object application = navContext != null ? navContext.getApplication() : null;
        Application application2 = application instanceof Application ? (Application) application : null;
        if (application2 != null) {
            cVar.a(c0.APPLICATION_KEY, application2);
        }
        return cVar;
    }

    @Override // androidx.lifecycle.h
    public ViewModelProvider.Factory getDefaultViewModelProviderFactory() {
        return this.h.l;
    }

    public final NavDestination getDestination() {
        return this.b;
    }

    public final String getId() {
        return this.f;
    }

    @Override // androidx.lifecycle.LifecycleOwner
    public Lifecycle getLifecycle() {
        return this.h.j;
    }

    public final Lifecycle.State getMaxLifecycle() {
        return this.h.k;
    }

    public final SavedStateHandle getSavedStateHandle() {
        return (SavedStateHandle) this.i.getValue();
    }

    @Override // defpackage.tq1
    public SavedStateRegistry getSavedStateRegistry() {
        return this.h.h.b;
    }

    @Override // androidx.lifecycle.ViewModelStoreOwner
    public ViewModelStore getViewModelStore() {
        v21 v21Var = this.h;
        if (!v21Var.i) {
            my1.k("You cannot access the NavBackStackEntry's ViewModels until it is added to the NavController's back stack (i.e., the Lifecycle of the NavBackStackEntry reaches the CREATED state).");
            return null;
        }
        if (v21Var.j.getCurrentState() == Lifecycle.State.DESTROYED) {
            my1.k("You cannot access the NavBackStackEntry's ViewModels after the NavBackStackEntry is destroyed.");
            return null;
        }
        n41 n41Var = v21Var.e;
        if (n41Var == null) {
            my1.k("You must call setViewModelStore() on your NavHostController before accessing the ViewModelStore of a navigation graph.");
            return null;
        }
        String str = v21Var.f;
        str.getClass();
        LinkedHashMap linkedHashMap = ((k31) n41Var).b;
        ViewModelStore viewModelStore = (ViewModelStore) linkedHashMap.get(str);
        if (viewModelStore != null) {
            return viewModelStore;
        }
        ViewModelStore viewModelStore2 = new ViewModelStore();
        linkedHashMap.put(str, viewModelStore2);
        return viewModelStore2;
    }

    public final void handleLifecycleEvent(Lifecycle.Event event) {
        event.getClass();
        v21 v21Var = this.h;
        v21Var.getClass();
        NavBackStackEntry navBackStackEntry = v21Var.a;
        Lifecycle.State targetState = event.getTargetState();
        targetState.getClass();
        navBackStackEntry.d = targetState;
        v21Var.d = event.getTargetState();
        v21Var.a();
    }

    public final int hashCode() {
        Set<String> setKeySet;
        int iHashCode = this.b.hashCode() + (this.f.hashCode() * 31);
        Bundle bundle = this.c;
        if (bundle != null && (setKeySet = bundle.keySet()) != null) {
            Iterator<T> it = setKeySet.iterator();
            while (it.hasNext()) {
                int i = iHashCode * 31;
                Object obj = bundle.get((String) it.next());
                iHashCode = i + (obj != null ? obj.hashCode() : 0);
            }
        }
        return getSavedStateRegistry().hashCode() + ((getLifecycle().hashCode() + (iHashCode * 31)) * 31);
    }

    public final void saveState(Bundle bundle) {
        bundle.getClass();
        v21 v21Var = this.h;
        v21Var.getClass();
        v21Var.h.b(bundle);
    }

    public final void setDestination(NavDestination navDestination) {
        navDestination.getClass();
        this.b = navDestination;
    }

    public final void setMaxLifecycle(Lifecycle.State state) {
        state.getClass();
        v21 v21Var = this.h;
        v21Var.getClass();
        v21Var.k = state;
        v21Var.a();
    }

    public final String toString() {
        return this.h.toString();
    }

    public final void updateState() {
        this.h.a();
    }

    private NavBackStackEntry(NavContext navContext, NavDestination navDestination, Bundle bundle, Lifecycle.State state, n41 n41Var, String str, Bundle bundle2) {
        this.a = navContext;
        this.b = navDestination;
        this.c = bundle;
        this.d = state;
        this.e = n41Var;
        this.f = str;
        this.g = bundle2;
        this.h = new v21(this);
        this.i = new j02(new ob(this, (byte) 5));
    }

    /* JADX WARN: Illegal instructions before constructor call */
    public NavBackStackEntry(NavContext navContext, NavDestination navDestination, Bundle bundle, Lifecycle.State state, n41 n41Var, String str, Bundle bundle2, int i, qw qwVar) {
        bundle = (i & 4) != 0 ? null : bundle;
        state = (i & 8) != 0 ? Lifecycle.State.CREATED : state;
        n41Var = (i & 16) != 0 ? null : n41Var;
        if ((i & 32) != 0) {
            Companion.getClass();
            str = UUID.randomUUID().toString();
            str.getClass();
        }
        this(navContext, navDestination, bundle, state, n41Var, str, (i & 64) != 0 ? null : bundle2);
    }

    public /* synthetic */ NavBackStackEntry(NavContext navContext, NavDestination navDestination, Bundle bundle, Lifecycle.State state, n41 n41Var, String str, Bundle bundle2, qw qwVar) {
        this(navContext, navDestination, bundle, state, n41Var, str, bundle2);
    }

    public /* synthetic */ NavBackStackEntry(NavBackStackEntry navBackStackEntry, Bundle bundle, int i, qw qwVar) {
        this(navBackStackEntry, (i & 2) != 0 ? navBackStackEntry.getArguments() : bundle);
    }
}
