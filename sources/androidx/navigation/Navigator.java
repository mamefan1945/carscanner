package androidx.navigation;

import android.os.Bundle;
import androidx.navigation.NavDestination;
import defpackage.a12;
import defpackage.cp;
import defpackage.d41;
import defpackage.hd0;
import defpackage.im0;
import defpackage.j90;
import defpackage.my1;
import defpackage.t31;
import defpackage.vs1;
import defpackage.zx;
import java.util.List;
import java.util.ListIterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class Navigator<D extends NavDestination> {
    public NavigatorState a;
    public boolean b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface Extras {
    }

    public Navigator(String str) {
        str.getClass();
    }

    public abstract D createDestination();

    public final NavigatorState getState() {
        NavigatorState navigatorState = this.a;
        if (navigatorState != null) {
            return navigatorState;
        }
        my1.k("You cannot access the Navigator's state until the Navigator is attached");
        return null;
    }

    public final boolean isAttached() {
        return this.b;
    }

    public void navigate(List<NavBackStackEntry> list, NavOptions navOptions, Extras extras) {
        list.getClass();
        j90 j90Var = new j90(new zx(new a12(new cp(list, (byte) 0), new hd0(this, navOptions, extras, (byte) 1), (byte) 1), new vs1((byte) 0)));
        while (j90Var.hasNext()) {
            getState().push((NavBackStackEntry) j90Var.next());
        }
    }

    public void onAttach(NavigatorState navigatorState) {
        navigatorState.getClass();
        this.a = navigatorState;
        this.b = true;
    }

    public void onLaunchSingleTop(NavBackStackEntry navBackStackEntry) {
        navBackStackEntry.getClass();
        NavDestination destination = navBackStackEntry.getDestination();
        if (destination == null) {
            destination = null;
        }
        if (destination == null) {
            return;
        }
        d41 d41Var = new d41();
        d41Var.a = true;
        d41Var.b = false;
        d41Var.c = -1;
        d41Var.d = false;
        d41Var.e = false;
        navigate(destination, null, d41Var.a(), null);
        getState().onLaunchSingleTop(navBackStackEntry);
    }

    public void onRestoreState(Bundle bundle) {
        bundle.getClass();
    }

    public Bundle onSaveState() {
        return null;
    }

    public void popBackStack(NavBackStackEntry navBackStackEntry, boolean z) {
        navBackStackEntry.getClass();
        List<NavBackStackEntry> value = getState().getBackStack().getValue();
        if (!value.contains(navBackStackEntry)) {
            t31.c("popBackStack was called with ", navBackStackEntry, " which does not exist in back stack ", value);
            return;
        }
        ListIterator<NavBackStackEntry> listIterator = value.listIterator(value.size());
        NavBackStackEntry navBackStackEntryPrevious = null;
        while (popBackStack()) {
            navBackStackEntryPrevious = listIterator.previous();
            if (im0.c(navBackStackEntryPrevious, navBackStackEntry)) {
                break;
            }
        }
        if (navBackStackEntryPrevious != null) {
            getState().pop(navBackStackEntryPrevious, z);
        }
    }

    public Navigator() {
    }

    public NavDestination navigate(D d, Bundle bundle, NavOptions navOptions, Extras extras) {
        d.getClass();
        return d;
    }

    public boolean popBackStack() {
        return true;
    }
}
