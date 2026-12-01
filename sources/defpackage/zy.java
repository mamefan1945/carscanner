package defpackage;

import android.content.Context;
import android.util.Log;
import androidx.fragment.app.DialogFragment;
import androidx.fragment.app.Fragment;
import androidx.fragment.app.FragmentManager;
import androidx.fragment.app.FragmentOnAttachListener;
import androidx.lifecycle.Lifecycle;
import androidx.navigation.NavBackStackEntry;
import androidx.navigation.NavDestination;
import androidx.navigation.NavOptions;
import androidx.navigation.Navigator;
import androidx.navigation.NavigatorState;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.LinkedHashSet;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@y51("dialog")
public final class zy extends Navigator<wy> {
    public final Context c;
    public final FragmentManager d;
    public final LinkedHashSet e = new LinkedHashSet();
    public final yy f = new yy(this);
    public final LinkedHashMap g = new LinkedHashMap();

    public zy(Context context, FragmentManager fragmentManager) {
        this.c = context;
        this.d = fragmentManager;
    }

    public final DialogFragment a(NavBackStackEntry navBackStackEntry) {
        NavDestination destination = navBackStackEntry.getDestination();
        destination.getClass();
        wy wyVar = (wy) destination;
        String str = wyVar.g;
        if (str == null) {
            my1.k("DialogFragment class was not set");
            return null;
        }
        char cCharAt = str.charAt(0);
        Context context = this.c;
        if (cCharAt == '.') {
            str = context.getPackageName() + str;
        }
        Fragment fragmentInstantiate = this.d.getFragmentFactory().instantiate(context.getClassLoader(), str);
        fragmentInstantiate.getClass();
        if (DialogFragment.class.isAssignableFrom(fragmentInstantiate.getClass())) {
            DialogFragment dialogFragment = (DialogFragment) fragmentInstantiate;
            dialogFragment.setArguments(navBackStackEntry.getArguments());
            dialogFragment.getLifecycle().addObserver(this.f);
            this.g.put(navBackStackEntry.getId(), dialogFragment);
            return dialogFragment;
        }
        StringBuilder sb = new StringBuilder("Dialog destination ");
        String str2 = wyVar.g;
        if (str2 != null) {
            p5.i(b2.s(sb, str2, " is not an instance of DialogFragment"));
            return null;
        }
        my1.k("DialogFragment class was not set");
        return null;
    }

    public final void b(int i, NavBackStackEntry navBackStackEntry, boolean z) {
        NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) uo.I(i - 1, getState().getBackStack().getValue());
        boolean zE = uo.E(getState().getTransitionsInProgress().getValue(), navBackStackEntry2);
        getState().popWithTransition(navBackStackEntry, z);
        if (navBackStackEntry2 == null || zE) {
            return;
        }
        getState().markTransitionComplete(navBackStackEntry2);
    }

    @Override // androidx.navigation.Navigator
    public final NavDestination createDestination() {
        return new wy(this);
    }

    @Override // androidx.navigation.Navigator
    public final void navigate(List list, NavOptions navOptions, Navigator.Extras extras) {
        list.getClass();
        FragmentManager fragmentManager = this.d;
        if (fragmentManager.isStateSaved()) {
            Log.i("DialogFragmentNavigator", "Ignoring navigate() call: FragmentManager has already saved its state");
            return;
        }
        Iterator it = list.iterator();
        while (it.hasNext()) {
            NavBackStackEntry navBackStackEntry = (NavBackStackEntry) it.next();
            a(navBackStackEntry).show(fragmentManager, navBackStackEntry.getId());
            NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) uo.N(getState().getBackStack().getValue());
            boolean zE = uo.E(getState().getTransitionsInProgress().getValue(), navBackStackEntry2);
            getState().pushWithTransition(navBackStackEntry);
            if (navBackStackEntry2 != null && !zE) {
                getState().markTransitionComplete(navBackStackEntry2);
            }
        }
    }

    @Override // androidx.navigation.Navigator
    public final void onAttach(NavigatorState navigatorState) {
        Lifecycle lifecycle;
        navigatorState.getClass();
        super.onAttach(navigatorState);
        Iterator<NavBackStackEntry> it = navigatorState.getBackStack().getValue().iterator();
        while (true) {
            boolean zHasNext = it.hasNext();
            FragmentManager fragmentManager = this.d;
            if (!zHasNext) {
                fragmentManager.addFragmentOnAttachListener(new FragmentOnAttachListener() { // from class: vy
                    @Override // androidx.fragment.app.FragmentOnAttachListener
                    public final void onAttachFragment(FragmentManager fragmentManager2, Fragment fragment) {
                        fragmentManager2.getClass();
                        fragment.getClass();
                        zy zyVar = this.a;
                        LinkedHashSet linkedHashSet = zyVar.e;
                        if (d72.c(linkedHashSet).remove(fragment.getTag())) {
                            fragment.getLifecycle().addObserver(zyVar.f);
                        }
                        LinkedHashMap linkedHashMap = zyVar.g;
                        String tag = fragment.getTag();
                        d72.d(linkedHashMap);
                        linkedHashMap.remove(tag);
                    }
                });
                return;
            }
            NavBackStackEntry next = it.next();
            DialogFragment dialogFragment = (DialogFragment) fragmentManager.findFragmentByTag(next.getId());
            if (dialogFragment == null || (lifecycle = dialogFragment.getLifecycle()) == null) {
                this.e.add(next.getId());
            } else {
                lifecycle.addObserver(this.f);
            }
        }
    }

    @Override // androidx.navigation.Navigator
    public final void onLaunchSingleTop(NavBackStackEntry navBackStackEntry) {
        navBackStackEntry.getClass();
        FragmentManager fragmentManager = this.d;
        if (fragmentManager.isStateSaved()) {
            Log.i("DialogFragmentNavigator", "Ignoring onLaunchSingleTop() call: FragmentManager has already saved its state");
            return;
        }
        DialogFragment dialogFragment = (DialogFragment) this.g.get(navBackStackEntry.getId());
        if (dialogFragment == null) {
            Fragment fragmentFindFragmentByTag = fragmentManager.findFragmentByTag(navBackStackEntry.getId());
            dialogFragment = fragmentFindFragmentByTag instanceof DialogFragment ? (DialogFragment) fragmentFindFragmentByTag : null;
        }
        if (dialogFragment != null) {
            dialogFragment.getLifecycle().removeObserver(this.f);
            dialogFragment.dismiss();
        }
        a(navBackStackEntry).show(fragmentManager, navBackStackEntry.getId());
        getState().onLaunchSingleTopWithTransition(navBackStackEntry);
    }

    @Override // androidx.navigation.Navigator
    public final void popBackStack(NavBackStackEntry navBackStackEntry, boolean z) {
        navBackStackEntry.getClass();
        FragmentManager fragmentManager = this.d;
        if (fragmentManager.isStateSaved()) {
            Log.i("DialogFragmentNavigator", "Ignoring popBackStack() call: FragmentManager has already saved its state");
            return;
        }
        List<NavBackStackEntry> value = getState().getBackStack().getValue();
        int iIndexOf = value.indexOf(navBackStackEntry);
        Iterator it = uo.R(value.subList(iIndexOf, value.size())).iterator();
        while (it.hasNext()) {
            Fragment fragmentFindFragmentByTag = fragmentManager.findFragmentByTag(((NavBackStackEntry) it.next()).getId());
            if (fragmentFindFragmentByTag != null) {
                ((DialogFragment) fragmentFindFragmentByTag).dismiss();
            }
        }
        b(iIndexOf, navBackStackEntry, z);
    }
}
