package defpackage;

import androidx.fragment.app.Fragment;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleObserver;
import androidx.lifecycle.LifecycleOwner;
import androidx.lifecycle.LiveData;
import androidx.lifecycle.MediatorLiveData;
import androidx.navigation.NavBackStackEntry;
import androidx.navigation.NavDestination;
import androidx.navigation.NavOptions;
import androidx.navigation.Navigator;
import androidx.navigation.fragment.FragmentNavigator;
import java.util.ArrayList;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class hd0 implements Function1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;
    public final /* synthetic */ Object c;
    public final /* synthetic */ Object d;

    public /* synthetic */ hd0(Object obj, Object obj2, Object obj3, byte b) {
        this.a = b;
        this.b = obj;
        this.c = obj2;
        this.d = obj3;
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        Object obj2;
        NavDestination navDestinationNavigate;
        byte b = this.a;
        boolean z = true;
        Object obj3 = this.d;
        Object obj4 = this.c;
        Object obj5 = this.b;
        switch (b) {
            case 0:
                FragmentNavigator fragmentNavigator = (FragmentNavigator) obj5;
                Fragment fragment = (Fragment) obj4;
                NavBackStackEntry navBackStackEntry = (NavBackStackEntry) obj3;
                LifecycleOwner lifecycleOwner = (LifecycleOwner) obj;
                ArrayList arrayList = fragmentNavigator.g;
                if (arrayList == null || !arrayList.isEmpty()) {
                    int size = arrayList.size();
                    int i = 0;
                    do {
                        if (i < size) {
                            obj2 = arrayList.get(i);
                            i++;
                        } else {
                            z = false;
                        }
                    } while (!im0.c(((z91) obj2).a, fragment.getTag()));
                } else {
                    z = false;
                }
                if (lifecycleOwner != null && !z) {
                    Lifecycle lifecycle = fragment.getViewLifecycleOwner().getLifecycle();
                    if (lifecycle.getCurrentState().isAtLeast(Lifecycle.State.CREATED)) {
                        lifecycle.addObserver((LifecycleObserver) fragmentNavigator.i.invoke(navBackStackEntry));
                    }
                }
                return w82.INSTANCE;
            case 1:
                Navigator navigator = (Navigator) obj5;
                NavOptions navOptions = (NavOptions) obj4;
                Navigator.Extras extras = (Navigator.Extras) obj3;
                NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) obj;
                navBackStackEntry2.getClass();
                NavDestination destination = navBackStackEntry2.getDestination();
                if (destination == null) {
                    destination = null;
                }
                if (destination == null || (navDestinationNavigate = navigator.navigate(destination, navBackStackEntry2.getArguments(), navOptions, extras)) == null) {
                    return null;
                }
                return navDestinationNavigate.equals(destination) ? navBackStackEntry2 : navigator.getState().createBackStackEntry(navDestinationNavigate, navDestinationNavigate.addInDefaultArgs(navBackStackEntry2.getArguments()));
            default:
                oj1 oj1Var = (oj1) obj4;
                MediatorLiveData mediatorLiveData = (MediatorLiveData) obj3;
                LiveData liveData = (LiveData) ((Function1) obj5).invoke(obj);
                Object obj6 = oj1Var.element;
                if (obj6 != liveData) {
                    if (obj6 != null) {
                        mediatorLiveData.removeSource((LiveData) obj6);
                    }
                    oj1Var.element = liveData;
                    if (liveData != null) {
                        mediatorLiveData.addSource(liveData, new jd0(new p42(mediatorLiveData, (byte) 0), (byte) 1));
                    }
                }
                return w82.INSTANCE;
        }
    }
}
