package androidx.navigation.fragment;

import android.content.Context;
import android.content.res.TypedArray;
import android.os.Bundle;
import android.util.AttributeSet;
import android.util.Log;
import androidx.fragment.app.Fragment;
import androidx.fragment.app.FragmentManager;
import androidx.fragment.app.FragmentOnAttachListener;
import androidx.fragment.app.FragmentTransaction;
import androidx.lifecycle.ViewModel;
import androidx.lifecycle.ViewModelProvider;
import androidx.lifecycle.ViewModelStore;
import androidx.lifecycle.viewmodel.b;
import androidx.navigation.NavBackStackEntry;
import androidx.navigation.NavDestination;
import androidx.navigation.NavOptions;
import androidx.navigation.Navigator;
import androidx.navigation.NavigatorProvider;
import androidx.navigation.NavigatorState;
import androidx.navigation.fragment.FragmentNavigator;
import defpackage.ah2;
import defpackage.ap;
import defpackage.fd0;
import defpackage.he;
import defpackage.i;
import defpackage.id0;
import defpackage.im0;
import defpackage.my1;
import defpackage.pj1;
import defpackage.uo;
import defpackage.v2;
import defpackage.vo;
import defpackage.w82;
import defpackage.wh1;
import defpackage.y51;
import defpackage.yk0;
import defpackage.z91;
import java.lang.ref.WeakReference;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.ListIterator;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@y51("fragment")
public class FragmentNavigator extends Navigator<Destination> {
    public final Context c;
    public final FragmentManager d;
    public final int e;
    public final LinkedHashSet f;
    public final ArrayList g;
    public final fd0 h;
    public final i i;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class a extends ViewModel {
        public WeakReference<Function0<w82>> completeTransition;

        @Override // androidx.lifecycle.ViewModel
        public final void onCleared() {
            super.onCleared();
            WeakReference<Function0<w82>> weakReference = this.completeTransition;
            if (weakReference == null) {
                im0.v("completeTransition");
                throw null;
            }
            Function0<w82> function0 = weakReference.get();
            if (function0 != null) {
                function0.invoke();
            }
        }
    }

    public FragmentNavigator(Context context, FragmentManager fragmentManager, int i) {
        context.getClass();
        fragmentManager.getClass();
        this.c = context;
        this.d = fragmentManager;
        this.e = i;
        this.f = new LinkedHashSet();
        this.g = new ArrayList();
        this.h = new fd0(this, (byte) 0);
        this.i = new i(this, (byte) 2);
    }

    public static void a(FragmentNavigator fragmentNavigator, String str, int i) {
        int size;
        int i2 = 0;
        boolean z = (i & 2) == 0;
        boolean z2 = (i & 4) != 0;
        ArrayList arrayList = fragmentNavigator.g;
        if (z2) {
            arrayList.getClass();
            int size2 = arrayList.size() - 1;
            if (size2 >= 0) {
                int i3 = 0;
                while (true) {
                    Object obj = arrayList.get(i2);
                    z91 z91Var = (z91) obj;
                    z91Var.getClass();
                    if (!im0.c(z91Var.a, str)) {
                        if (i3 != i2) {
                            arrayList.set(i3, obj);
                        }
                        i3++;
                    }
                    if (i2 == size2) {
                        break;
                    } else {
                        i2++;
                    }
                }
                i2 = i3;
            }
            if (i2 < arrayList.size() && i2 <= (size = arrayList.size() - 1)) {
                while (true) {
                    arrayList.remove(size);
                    if (size == i2) {
                        break;
                    } else {
                        size--;
                    }
                }
            }
        }
        arrayList.add(new z91(str, Boolean.valueOf(z)));
    }

    public static boolean d() {
        return Log.isLoggable(FragmentManager.TAG, 2) || Log.isLoggable("FragmentNavigator", 2);
    }

    private final void navigate(NavBackStackEntry navBackStackEntry, NavOptions navOptions, Navigator.Extras extras) {
        boolean zIsEmpty = getState().getBackStack().getValue().isEmpty();
        if (navOptions != null && !zIsEmpty && navOptions.shouldRestoreState() && this.f.remove(navBackStackEntry.getId())) {
            this.d.restoreBackStack(navBackStackEntry.getId());
            getState().pushWithTransition(navBackStackEntry);
            return;
        }
        FragmentTransaction fragmentTransactionC = c(navBackStackEntry, navOptions);
        if (!zIsEmpty) {
            NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) uo.N(getState().getBackStack().getValue());
            if (navBackStackEntry2 != null) {
                a(this, navBackStackEntry2.getId(), 6);
            }
            a(this, navBackStackEntry.getId(), 6);
            fragmentTransactionC.addToBackStack(navBackStackEntry.getId());
        }
        fragmentTransactionC.commit();
        if (d()) {
            Log.v("FragmentNavigator", "Calling pushWithTransition via navigate() on entry " + navBackStackEntry);
        }
        getState().pushWithTransition(navBackStackEntry);
    }

    public final void b(Fragment fragment, NavBackStackEntry navBackStackEntry, NavigatorState navigatorState) {
        ViewModelStore viewModelStore = fragment.getViewModelStore();
        viewModelStore.getClass();
        yk0 yk0Var = new yk0();
        yk0Var.a(pj1.a(a.class), new v2((byte) 8));
        a aVar = (a) new ViewModelProvider(viewModelStore, yk0Var.b(), b.INSTANCE).get(a.class);
        WeakReference<Function0<w82>> weakReference = new WeakReference<>(new he(navBackStackEntry, navigatorState, this, fragment));
        aVar.getClass();
        aVar.completeTransition = weakReference;
    }

    public final FragmentTransaction c(NavBackStackEntry navBackStackEntry, NavOptions navOptions) {
        NavDestination destination = navBackStackEntry.getDestination();
        destination.getClass();
        Bundle arguments = navBackStackEntry.getArguments();
        String className = ((Destination) destination).getClassName();
        char cCharAt = className.charAt(0);
        Context context = this.c;
        if (cCharAt == '.') {
            className = context.getPackageName() + className;
        }
        FragmentManager fragmentManager = this.d;
        Fragment fragmentInstantiate = fragmentManager.getFragmentFactory().instantiate(context.getClassLoader(), className);
        fragmentInstantiate.getClass();
        fragmentInstantiate.setArguments(arguments);
        FragmentTransaction fragmentTransactionBeginTransaction = fragmentManager.beginTransaction();
        fragmentTransactionBeginTransaction.getClass();
        int enterAnim = navOptions != null ? navOptions.getEnterAnim() : -1;
        int exitAnim = navOptions != null ? navOptions.getExitAnim() : -1;
        int popEnterAnim = navOptions != null ? navOptions.getPopEnterAnim() : -1;
        int popExitAnim = navOptions != null ? navOptions.getPopExitAnim() : -1;
        if (enterAnim != -1 || exitAnim != -1 || popEnterAnim != -1 || popExitAnim != -1) {
            if (enterAnim == -1) {
                enterAnim = 0;
            }
            if (exitAnim == -1) {
                exitAnim = 0;
            }
            if (popEnterAnim == -1) {
                popEnterAnim = 0;
            }
            fragmentTransactionBeginTransaction.setCustomAnimations(enterAnim, exitAnim, popEnterAnim, popExitAnim != -1 ? popExitAnim : 0);
        }
        fragmentTransactionBeginTransaction.replace(this.e, fragmentInstantiate, navBackStackEntry.getId());
        fragmentTransactionBeginTransaction.setPrimaryNavigationFragment(fragmentInstantiate);
        fragmentTransactionBeginTransaction.setReorderingAllowed(true);
        return fragmentTransactionBeginTransaction;
    }

    @Override // androidx.navigation.Navigator
    public Destination createDestination() {
        return new Destination(this);
    }

    public Fragment instantiateFragment(Context context, FragmentManager fragmentManager, String str, Bundle bundle) {
        context.getClass();
        fragmentManager.getClass();
        str.getClass();
        Fragment fragmentInstantiate = fragmentManager.getFragmentFactory().instantiate(context.getClassLoader(), str);
        fragmentInstantiate.getClass();
        return fragmentInstantiate;
    }

    @Override // androidx.navigation.Navigator
    public final void onAttach(final NavigatorState navigatorState) {
        navigatorState.getClass();
        super.onAttach(navigatorState);
        if (d()) {
            Log.v("FragmentNavigator", "onAttach");
        }
        FragmentOnAttachListener fragmentOnAttachListener = new FragmentOnAttachListener() { // from class: gd0
            @Override // androidx.fragment.app.FragmentOnAttachListener
            public final void onAttachFragment(FragmentManager fragmentManager, Fragment fragment) {
                NavBackStackEntry navBackStackEntryPrevious;
                fragmentManager.getClass();
                fragment.getClass();
                NavigatorState navigatorState2 = navigatorState;
                List<NavBackStackEntry> value = navigatorState2.getBackStack().getValue();
                ListIterator<NavBackStackEntry> listIterator = value.listIterator(value.size());
                do {
                    if (!listIterator.hasPrevious()) {
                        navBackStackEntryPrevious = null;
                        break;
                    }
                    navBackStackEntryPrevious = listIterator.previous();
                } while (!im0.c(navBackStackEntryPrevious.getId(), fragment.getTag()));
                NavBackStackEntry navBackStackEntry = navBackStackEntryPrevious;
                boolean zD = FragmentNavigator.d();
                FragmentNavigator fragmentNavigator = this;
                if (zD) {
                    Log.v("FragmentNavigator", "Attaching fragment " + fragment + " associated with entry " + navBackStackEntry + " to FragmentManager " + fragmentNavigator.d);
                }
                if (navBackStackEntry != null) {
                    fragment.getViewLifecycleOwnerLiveData().observe(fragment, new jd0(new hd0(fragmentNavigator, fragment, navBackStackEntry, (byte) 0), (byte) 0));
                    fragment.getLifecycle().addObserver(fragmentNavigator.h);
                    fragmentNavigator.b(fragment, navBackStackEntry, navigatorState2);
                }
            }
        };
        FragmentManager fragmentManager = this.d;
        fragmentManager.addFragmentOnAttachListener(fragmentOnAttachListener);
        fragmentManager.addOnBackStackChangedListener(new id0(navigatorState, this));
    }

    @Override // androidx.navigation.Navigator
    public final void onLaunchSingleTop(NavBackStackEntry navBackStackEntry) {
        navBackStackEntry.getClass();
        FragmentManager fragmentManager = this.d;
        if (fragmentManager.isStateSaved()) {
            Log.i("FragmentNavigator", "Ignoring onLaunchSingleTop() call: FragmentManager has already saved its state");
            return;
        }
        FragmentTransaction fragmentTransactionC = c(navBackStackEntry, null);
        List<NavBackStackEntry> value = getState().getBackStack().getValue();
        if (value.size() > 1) {
            NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) uo.I(value.size() - 2, value);
            if (navBackStackEntry2 != null) {
                a(this, navBackStackEntry2.getId(), 6);
            }
            a(this, navBackStackEntry.getId(), 4);
            fragmentManager.popBackStack(navBackStackEntry.getId(), 1);
            a(this, navBackStackEntry.getId(), 2);
            fragmentTransactionC.addToBackStack(navBackStackEntry.getId());
        }
        fragmentTransactionC.commit();
        getState().onLaunchSingleTop(navBackStackEntry);
    }

    @Override // androidx.navigation.Navigator
    public final void onRestoreState(Bundle bundle) {
        bundle.getClass();
        ArrayList<String> stringArrayList = bundle.getStringArrayList("androidx-nav-fragment:navigator:savedIds");
        if (stringArrayList != null) {
            LinkedHashSet linkedHashSet = this.f;
            linkedHashSet.clear();
            ap.A(stringArrayList, linkedHashSet);
        }
    }

    @Override // androidx.navigation.Navigator
    public final Bundle onSaveState() {
        LinkedHashSet linkedHashSet = this.f;
        if (linkedHashSet.isEmpty()) {
            return null;
        }
        return ah2.a(new z91("androidx-nav-fragment:navigator:savedIds", new ArrayList(linkedHashSet)));
    }

    @Override // androidx.navigation.Navigator
    public final void popBackStack(NavBackStackEntry navBackStackEntry, boolean z) {
        navBackStackEntry.getClass();
        FragmentManager fragmentManager = this.d;
        if (fragmentManager.isStateSaved()) {
            Log.i("FragmentNavigator", "Ignoring popBackStack() call: FragmentManager has already saved its state");
            return;
        }
        List<NavBackStackEntry> value = getState().getBackStack().getValue();
        int iIndexOf = value.indexOf(navBackStackEntry);
        List<NavBackStackEntry> listSubList = value.subList(iIndexOf, value.size());
        NavBackStackEntry navBackStackEntry2 = (NavBackStackEntry) uo.G(value);
        NavBackStackEntry navBackStackEntry3 = (NavBackStackEntry) uo.I(iIndexOf - 1, value);
        if (navBackStackEntry3 != null) {
            a(this, navBackStackEntry3.getId(), 6);
        }
        ArrayList arrayList = new ArrayList();
        Iterator<T> it = listSubList.iterator();
        while (true) {
            int i = 0;
            if (!it.hasNext()) {
                int size = arrayList.size();
                while (i < size) {
                    Object obj = arrayList.get(i);
                    i++;
                    a(this, ((NavBackStackEntry) obj).getId(), 4);
                }
                if (z) {
                    for (NavBackStackEntry navBackStackEntry4 : uo.R(listSubList)) {
                        if (im0.c(navBackStackEntry4, navBackStackEntry2)) {
                            Log.i("FragmentNavigator", "FragmentManager cannot save the state of the initial destination " + navBackStackEntry4);
                        } else {
                            fragmentManager.saveBackStack(navBackStackEntry4.getId());
                            this.f.add(navBackStackEntry4.getId());
                        }
                    }
                } else {
                    fragmentManager.popBackStack(navBackStackEntry.getId(), 1);
                }
                if (d()) {
                    Log.v("FragmentNavigator", "Calling popWithTransition via popBackStack() on entry " + navBackStackEntry + " with savedState " + z);
                }
                getState().popWithTransition(navBackStackEntry, z);
                return;
            }
            Object next = it.next();
            NavBackStackEntry navBackStackEntry5 = (NavBackStackEntry) next;
            ArrayList arrayList2 = this.g;
            arrayList2.getClass();
            String id = navBackStackEntry5.getId();
            Iterator it2 = arrayList2.iterator();
            while (true) {
                if (!it2.hasNext()) {
                    i = -1;
                    break;
                }
                z91 z91Var = (z91) it2.next();
                z91Var.getClass();
                String str = (String) z91Var.a;
                if (i < 0) {
                    vo.q();
                    throw null;
                }
                if (im0.c(id, str)) {
                    break;
                } else {
                    i++;
                }
            }
            if (i >= 0 || !im0.c(navBackStackEntry5.getId(), navBackStackEntry2.getId())) {
                arrayList.add(next);
            }
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Destination extends NavDestination {
        public String g;

        /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
        public Destination(NavigatorProvider navigatorProvider) {
            this((Navigator<? extends Destination>) navigatorProvider.getNavigator(FragmentNavigator.class));
            navigatorProvider.getClass();
        }

        @Override // androidx.navigation.NavDestination
        public final boolean equals(Object obj) {
            if (this == obj) {
                return true;
            }
            return obj != null && (obj instanceof Destination) && super.equals(obj) && im0.c(this.g, ((Destination) obj).g);
        }

        public final String getClassName() {
            String str = this.g;
            if (str != null) {
                str.getClass();
                return str;
            }
            my1.k("Fragment class was not set");
            return null;
        }

        @Override // androidx.navigation.NavDestination
        public final int hashCode() {
            int iHashCode = super.hashCode() * 31;
            String str = this.g;
            return iHashCode + (str != null ? str.hashCode() : 0);
        }

        @Override // androidx.navigation.NavDestination
        public final void onInflate(Context context, AttributeSet attributeSet) {
            context.getClass();
            attributeSet.getClass();
            super.onInflate(context, attributeSet);
            TypedArray typedArrayObtainAttributes = context.getResources().obtainAttributes(attributeSet, wh1.FragmentNavigator);
            typedArrayObtainAttributes.getClass();
            String string = typedArrayObtainAttributes.getString(wh1.FragmentNavigator_android_name);
            if (string != null) {
                setClassName(string);
            }
            typedArrayObtainAttributes.recycle();
        }

        public final Destination setClassName(String str) {
            str.getClass();
            this.g = str;
            return this;
        }

        @Override // androidx.navigation.NavDestination
        public final String toString() {
            StringBuilder sb = new StringBuilder(super.toString());
            sb.append(" class=");
            String str = this.g;
            if (str == null) {
                sb.append("null");
            } else {
                sb.append(str);
            }
            return sb.toString();
        }

        /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
        public Destination(Navigator<? extends Destination> navigator) {
            super(navigator);
            navigator.getClass();
        }
    }

    @Override // androidx.navigation.Navigator
    public void navigate(List<NavBackStackEntry> list, NavOptions navOptions, Navigator.Extras extras) {
        list.getClass();
        if (this.d.isStateSaved()) {
            Log.i("FragmentNavigator", "Ignoring navigate() call: FragmentManager has already saved its state");
            return;
        }
        Iterator<NavBackStackEntry> it = list.iterator();
        while (it.hasNext()) {
            navigate(it.next(), navOptions, extras);
        }
    }
}
