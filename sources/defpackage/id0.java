package defpackage;

import android.util.Log;
import androidx.activity.BackEventCompat;
import androidx.fragment.app.Fragment;
import androidx.fragment.app.FragmentManager;
import androidx.navigation.NavBackStackEntry;
import androidx.navigation.NavigatorState;
import androidx.navigation.fragment.FragmentNavigator;
import java.util.ArrayList;
import java.util.List;
import java.util.ListIterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class id0 implements FragmentManager.OnBackStackChangedListener {
    public final /* synthetic */ NavigatorState a;
    public final /* synthetic */ FragmentNavigator b;

    public id0(NavigatorState navigatorState, FragmentNavigator fragmentNavigator) {
        this.a = navigatorState;
        this.b = fragmentNavigator;
    }

    @Override // androidx.fragment.app.FragmentManager.OnBackStackChangedListener
    public final void onBackStackChangeCommitted(Fragment fragment, boolean z) {
        Object obj;
        Object objPrevious;
        FragmentNavigator fragmentNavigator = this.b;
        ArrayList arrayList = fragmentNavigator.g;
        fragment.getClass();
        NavigatorState navigatorState = this.a;
        ArrayList arrayListP = uo.P(navigatorState.getTransitionsInProgress().getValue(), navigatorState.getBackStack().getValue());
        ListIterator listIterator = arrayListP.listIterator(arrayListP.size());
        do {
            obj = null;
            if (!listIterator.hasPrevious()) {
                objPrevious = null;
                break;
            }
            objPrevious = listIterator.previous();
        } while (!im0.c(((NavBackStackEntry) objPrevious).getId(), fragment.getTag()));
        NavBackStackEntry navBackStackEntry = (NavBackStackEntry) objPrevious;
        boolean z2 = z && arrayList.isEmpty() && fragment.isRemoving();
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj2 = arrayList.get(i);
            i++;
            if (im0.c(((z91) obj2).a, fragment.getTag())) {
                obj = obj2;
                break;
            }
        }
        z91 z91Var = (z91) obj;
        if (z91Var != null) {
            arrayList.remove(z91Var);
        }
        if (!z2 && FragmentNavigator.d()) {
            Log.v("FragmentNavigator", "OnBackStackChangedCommitted for fragment " + fragment + " associated with entry " + navBackStackEntry);
        }
        boolean z3 = z91Var != null && ((Boolean) z91Var.b).booleanValue();
        if (!z && !z3 && navBackStackEntry == null) {
            p5.i(b2.o("The fragment ", fragment, " is unknown to the FragmentNavigator. Please use the navigate() function to add fragments to the FragmentNavigator managed FragmentManager."));
            return;
        }
        if (navBackStackEntry != null) {
            fragmentNavigator.b(fragment, navBackStackEntry, navigatorState);
            if (z2) {
                if (FragmentNavigator.d()) {
                    Log.v("FragmentNavigator", "OnBackStackChangedCommitted for fragment " + fragment + " popping associated entry " + navBackStackEntry + " via system back");
                }
                navigatorState.popWithTransition(navBackStackEntry, false);
            }
        }
    }

    @Override // androidx.fragment.app.FragmentManager.OnBackStackChangedListener
    public final void onBackStackChangeStarted(Fragment fragment, boolean z) {
        NavBackStackEntry navBackStackEntryPrevious;
        fragment.getClass();
        if (z) {
            NavigatorState navigatorState = this.a;
            List<NavBackStackEntry> value = navigatorState.getBackStack().getValue();
            ListIterator<NavBackStackEntry> listIterator = value.listIterator(value.size());
            do {
                if (!listIterator.hasPrevious()) {
                    navBackStackEntryPrevious = null;
                    break;
                }
                navBackStackEntryPrevious = listIterator.previous();
            } while (!im0.c(navBackStackEntryPrevious.getId(), fragment.getTag()));
            NavBackStackEntry navBackStackEntry = navBackStackEntryPrevious;
            if (FragmentNavigator.d()) {
                Log.v("FragmentNavigator", "OnBackStackChangedStarted for fragment " + fragment + " associated with entry " + navBackStackEntry);
            }
            if (navBackStackEntry != null) {
                navigatorState.prepareForTransition(navBackStackEntry);
            }
        }
    }

    @Override // androidx.fragment.app.FragmentManager.OnBackStackChangedListener
    public final void onBackStackChangeCancelled() {
    }

    @Override // androidx.fragment.app.FragmentManager.OnBackStackChangedListener
    public final void onBackStackChanged() {
    }

    @Override // androidx.fragment.app.FragmentManager.OnBackStackChangedListener
    public final void onBackStackChangeProgressed(BackEventCompat backEventCompat) {
    }
}
