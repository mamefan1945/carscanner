package defpackage;

import android.util.Log;
import androidx.fragment.app.Fragment;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleOwner;
import androidx.lifecycle.n;
import androidx.navigation.NavBackStackEntry;
import androidx.navigation.fragment.FragmentNavigator;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class fd0 implements n {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ fd0(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // androidx.lifecycle.n
    public final void i(LifecycleOwner lifecycleOwner, Lifecycle.Event event) {
        byte b = this.a;
        int i = 0;
        Object obj = this.b;
        switch (b) {
            case 0:
                FragmentNavigator fragmentNavigator = (FragmentNavigator) obj;
                if (event == Lifecycle.Event.ON_DESTROY) {
                    Fragment fragment = (Fragment) lifecycleOwner;
                    Object obj2 = null;
                    for (Object obj3 : fragmentNavigator.getState().getTransitionsInProgress().getValue()) {
                        if (im0.c(((NavBackStackEntry) obj3).getId(), fragment.getTag())) {
                            obj2 = obj3;
                        }
                    }
                    NavBackStackEntry navBackStackEntry = (NavBackStackEntry) obj2;
                    if (navBackStackEntry != null) {
                        if (FragmentNavigator.d()) {
                            Log.v("FragmentNavigator", "Marking transition complete for entry " + navBackStackEntry + " due to fragment " + lifecycleOwner + " lifecycle reaching DESTROYED");
                        }
                        fragmentNavigator.getState().markTransitionComplete(navBackStackEntry);
                    }
                }
                break;
            case 1:
                ((xx1) obj).setValue(event.getTargetState());
                break;
            case 2:
                i31 i31Var = (i31) obj;
                i31Var.r = event.getTargetState();
                if (i31Var.c != null) {
                    ArrayList arrayListY = uo.Y(i31Var.f);
                    int size = arrayListY.size();
                    while (i < size) {
                        Object obj4 = arrayListY.get(i);
                        i++;
                        ((NavBackStackEntry) obj4).handleLifecycleEvent(event);
                    }
                }
                break;
            default:
                sq1 sq1Var = (sq1) obj;
                if (event == Lifecycle.Event.ON_START) {
                    sq1Var.h = true;
                } else if (event == Lifecycle.Event.ON_STOP) {
                    sq1Var.h = false;
                }
                break;
        }
    }
}
