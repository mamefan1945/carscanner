package defpackage;

import android.os.Bundle;
import android.util.Log;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.ViewModelStore;
import androidx.navigation.NavBackStackEntry;
import androidx.navigation.NavController;
import androidx.navigation.NavDestination;
import androidx.navigation.Navigator;
import androidx.navigation.NavigatorState;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.LinkedHashMap;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b31 extends NavigatorState {
    public final Navigator g;
    public final /* synthetic */ NavController h;

    public b31(NavController navController, Navigator navigator) {
        navigator.getClass();
        this.h = navController;
        this.g = navigator;
    }

    public final void a(NavBackStackEntry navBackStackEntry) {
        super.push(navBackStackEntry);
    }

    @Override // androidx.navigation.NavigatorState
    public final NavBackStackEntry createBackStackEntry(NavDestination navDestination, Bundle bundle) {
        navDestination.getClass();
        i31 i31Var = this.h.b;
        i31Var.getClass();
        return t21.a(NavBackStackEntry.Companion, i31Var.a.c, navDestination, bundle, i31Var.o(), i31Var.p);
    }

    /* JADX WARN: Code duplicated, block: B:21:0x0079  */
    @Override // androidx.navigation.NavigatorState
    public final void markTransitionComplete(NavBackStackEntry navBackStackEntry) {
        k31 k31Var;
        ViewModelStore viewModelStore;
        navBackStackEntry.getClass();
        i31 i31Var = this.h.b;
        xx1 xx1Var = i31Var.i;
        LinkedHashMap linkedHashMap = i31Var.x;
        boolean zC = im0.c(linkedHashMap.get(navBackStackEntry), Boolean.TRUE);
        super.markTransitionComplete(navBackStackEntry);
        linkedHashMap.remove(navBackStackEntry);
        cb cbVar = i31Var.f;
        if (cbVar.contains(navBackStackEntry)) {
            if (isNavigating()) {
                return;
            }
            i31Var.E();
            xx1 xx1Var2 = i31Var.g;
            ArrayList arrayList = new ArrayList(cbVar);
            xx1Var2.getClass();
            xx1Var2.f(null, arrayList);
            ArrayList arrayListA = i31Var.A();
            xx1Var.getClass();
            xx1Var.f(null, arrayListA);
            return;
        }
        i31Var.D(navBackStackEntry);
        if (navBackStackEntry.getLifecycle().getCurrentState().isAtLeast(Lifecycle.State.CREATED)) {
            navBackStackEntry.setMaxLifecycle(Lifecycle.State.DESTROYED);
        }
        if (!cbVar.isEmpty()) {
            Iterator it = cbVar.iterator();
            while (it.hasNext()) {
                if (im0.c(((NavBackStackEntry) it.next()).getId(), navBackStackEntry.getId())) {
                }
            }
            if (!zC) {
                String id = navBackStackEntry.getId();
                id.getClass();
                viewModelStore = (ViewModelStore) k31Var.b.remove(id);
                if (viewModelStore != null) {
                    viewModelStore.clear();
                }
            }
        } else if (!zC && (k31Var = i31Var.p) != null) {
            String id2 = navBackStackEntry.getId();
            id2.getClass();
            viewModelStore = (ViewModelStore) k31Var.b.remove(id2);
            if (viewModelStore != null) {
                viewModelStore.clear();
            }
        }
        i31Var.E();
        ArrayList arrayListA2 = i31Var.A();
        xx1Var.getClass();
        xx1Var.f(null, arrayListA2);
    }

    @Override // androidx.navigation.NavigatorState
    public final void pop(NavBackStackEntry navBackStackEntry, boolean z) {
        navBackStackEntry.getClass();
        i31 i31Var = this.h.b;
        i31Var.getClass();
        Navigator navigator = i31Var.t.getNavigator(navBackStackEntry.getDestination().getNavigatorName());
        i31Var.x.put(navBackStackEntry, Boolean.valueOf(z));
        if (!im0.c(navigator, this.g)) {
            Object obj = i31Var.u.get(navigator);
            obj.getClass();
            ((b31) obj).pop(navBackStackEntry, z);
            return;
        }
        e31 e31Var = i31Var.w;
        if (e31Var != null) {
            e31Var.invoke(navBackStackEntry);
            super.pop(navBackStackEntry, z);
            return;
        }
        cb cbVar = i31Var.f;
        int iIndexOf = cbVar.indexOf(navBackStackEntry);
        if (iIndexOf < 0) {
            du0.Companion.getClass();
            Log.i(i31.TAG, "Ignoring pop of " + navBackStackEntry + " as it was not found on the current back stack");
            return;
        }
        int i = iIndexOf + 1;
        if (i != cbVar.c) {
            i31Var.w(((NavBackStackEntry) cbVar.get(i)).getDestination().getId(), true, false);
        }
        i31.z(i31Var, navBackStackEntry);
        super.pop(navBackStackEntry, z);
        i31Var.b.invoke();
        i31Var.d();
    }

    @Override // androidx.navigation.NavigatorState
    public final void popWithTransition(NavBackStackEntry navBackStackEntry, boolean z) {
        navBackStackEntry.getClass();
        super.popWithTransition(navBackStackEntry, z);
    }

    @Override // androidx.navigation.NavigatorState
    public final void prepareForTransition(NavBackStackEntry navBackStackEntry) {
        navBackStackEntry.getClass();
        super.prepareForTransition(navBackStackEntry);
        i31 i31Var = this.h.b;
        i31Var.getClass();
        if (i31Var.f.contains(navBackStackEntry)) {
            navBackStackEntry.setMaxLifecycle(Lifecycle.State.STARTED);
        } else {
            my1.k("Cannot transition entry that is not in the back stack");
        }
    }

    @Override // androidx.navigation.NavigatorState
    public final void push(NavBackStackEntry navBackStackEntry) {
        navBackStackEntry.getClass();
        i31 i31Var = this.h.b;
        i31Var.getClass();
        Navigator navigator = i31Var.t.getNavigator(navBackStackEntry.getDestination().getNavigatorName());
        if (!im0.c(navigator, this.g)) {
            Object obj = i31Var.u.get(navigator);
            if (obj != null) {
                ((b31) obj).push(navBackStackEntry);
                return;
            } else {
                t31.f(navBackStackEntry.getDestination().getNavigatorName(), "NavigatorBackStack for ", " should already be created");
                return;
            }
        }
        Function1 function1 = i31Var.v;
        if (function1 != null) {
            function1.invoke(navBackStackEntry);
            super.push(navBackStackEntry);
            return;
        }
        cu0 cu0Var = du0.Companion;
        String str = "Ignoring add of destination " + navBackStackEntry.getDestination() + " outside of the call to navigate(). ";
        cu0Var.getClass();
        Log.i(i31.TAG, str);
    }
}
