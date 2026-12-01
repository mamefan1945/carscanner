package defpackage;

import android.util.Log;
import androidx.fragment.app.DialogFragment;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleOwner;
import androidx.lifecycle.n;
import androidx.navigation.NavBackStackEntry;
import java.util.Collection;
import java.util.Iterator;
import java.util.List;
import java.util.ListIterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yy implements n {
    public final /* synthetic */ zy a;

    public yy(zy zyVar) {
        this.a = zyVar;
    }

    @Override // androidx.lifecycle.n
    public final void i(LifecycleOwner lifecycleOwner, Lifecycle.Event event) {
        int iNextIndex;
        int i = xy.$EnumSwitchMapping$0[event.ordinal()];
        zy zyVar = this.a;
        if (i == 1) {
            DialogFragment dialogFragment = (DialogFragment) lifecycleOwner;
            List<NavBackStackEntry> value = zyVar.getState().getBackStack().getValue();
            if (!(value instanceof Collection) || !value.isEmpty()) {
                Iterator<T> it = value.iterator();
                while (it.hasNext()) {
                    if (im0.c(((NavBackStackEntry) it.next()).getId(), dialogFragment.getTag())) {
                        return;
                    }
                }
            }
            dialogFragment.dismiss();
            return;
        }
        Object obj = null;
        if (i == 2) {
            DialogFragment dialogFragment2 = (DialogFragment) lifecycleOwner;
            for (Object obj2 : zyVar.getState().getTransitionsInProgress().getValue()) {
                if (im0.c(((NavBackStackEntry) obj2).getId(), dialogFragment2.getTag())) {
                    obj = obj2;
                }
            }
            NavBackStackEntry navBackStackEntry = (NavBackStackEntry) obj;
            if (navBackStackEntry != null) {
                zyVar.getState().markTransitionComplete(navBackStackEntry);
                return;
            }
            return;
        }
        if (i != 3) {
            if (i != 4) {
                return;
            }
            DialogFragment dialogFragment3 = (DialogFragment) lifecycleOwner;
            for (Object obj3 : zyVar.getState().getTransitionsInProgress().getValue()) {
                if (im0.c(((NavBackStackEntry) obj3).getId(), dialogFragment3.getTag())) {
                    obj = obj3;
                }
            }
            NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) obj;
            if (navBackStackEntry2 != null) {
                zyVar.getState().markTransitionComplete(navBackStackEntry2);
            }
            dialogFragment3.getLifecycle().removeObserver(this);
            return;
        }
        DialogFragment dialogFragment4 = (DialogFragment) lifecycleOwner;
        if (dialogFragment4.requireDialog().isShowing()) {
            return;
        }
        List<NavBackStackEntry> value2 = zyVar.getState().getBackStack().getValue();
        ListIterator<NavBackStackEntry> listIterator = value2.listIterator(value2.size());
        while (true) {
            if (listIterator.hasPrevious()) {
                if (im0.c(listIterator.previous().getId(), dialogFragment4.getTag())) {
                    iNextIndex = listIterator.nextIndex();
                    break;
                }
            } else {
                iNextIndex = -1;
                break;
            }
        }
        NavBackStackEntry navBackStackEntry3 = (NavBackStackEntry) uo.I(iNextIndex, value2);
        if (!im0.c(uo.N(value2), navBackStackEntry3)) {
            Log.i("DialogFragmentNavigator", "Dialog " + dialogFragment4 + " was dismissed while it was not the top of the back stack, popping all dialogs above this dismissed dialog");
        }
        if (navBackStackEntry3 != null) {
            zyVar.b(iNextIndex, navBackStackEntry3, false);
        }
    }
}
