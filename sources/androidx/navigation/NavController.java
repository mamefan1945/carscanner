package androidx.navigation;

import android.app.Activity;
import android.content.Context;
import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;
import android.os.Parcelable;
import android.util.Log;
import androidx.activity.OnBackPressedDispatcher;
import androidx.core.app.TaskStackBuilder;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.LifecycleOwner;
import androidx.lifecycle.ViewModelProvider;
import androidx.lifecycle.ViewModelStore;
import androidx.lifecycle.ViewModelStoreOwner;
import androidx.lifecycle.d0;
import androidx.navigation.internal.NavContext;
import defpackage.a31;
import defpackage.ah2;
import defpackage.ap;
import defpackage.b2;
import defpackage.bj1;
import defpackage.c31;
import defpackage.cb;
import defpackage.cs;
import defpackage.d72;
import defpackage.dn1;
import defpackage.du0;
import defpackage.e03;
import defpackage.e41;
import defpackage.fd0;
import defpackage.fr;
import defpackage.i31;
import defpackage.ia3;
import defpackage.im0;
import defpackage.j02;
import defpackage.jj1;
import defpackage.k31;
import defpackage.kc;
import defpackage.kq0;
import defpackage.l31;
import defpackage.my1;
import defpackage.p5;
import defpackage.pj1;
import defpackage.pw2;
import defpackage.ts1;
import defpackage.u31;
import defpackage.uo;
import defpackage.v2;
import defpackage.vo;
import defpackage.w21;
import defpackage.w82;
import defpackage.x31;
import defpackage.xk0;
import defpackage.y21;
import defpackage.z21;
import defpackage.z40;
import defpackage.z91;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.ListIterator;
import java.util.Map;
import kotlin.jvm.functions.Function1;
import kotlin.reflect.KClass;
import kotlinx.coroutines.flow.Flow;
import kotlinx.coroutines.flow.StateFlow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class NavController {
    public static final a31 Companion = new a31();
    public static final String KEY_DEEP_LINK_ARGS = "android-support-nav:controller:deepLinkArgs";
    public static final String KEY_DEEP_LINK_EXTRAS = "android-support-nav:controller:deepLinkExtras";
    public static final String KEY_DEEP_LINK_HANDLED = "android-support-nav:controller:deepLinkHandled";
    public static final String KEY_DEEP_LINK_IDS = "android-support-nav:controller:deepLinkIds";
    public static final String KEY_DEEP_LINK_INTENT = "android-support-nav:controller:deepLinkIntent";
    public static boolean j = true;
    public final Context a;
    public final i31 b;
    public final NavContext c;
    public final Activity d;
    public boolean e;
    public OnBackPressedDispatcher f;
    public final c31 g;
    public boolean h;
    public final j02 i;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnDestinationChangedListener {
        void onDestinationChanged(NavController navController, NavDestination navDestination, Bundle bundle);
    }

    public NavController(Context context) {
        context.getClass();
        this.a = context;
        this.b = new i31(this, new z21(this, (byte) 0));
        this.c = new NavContext(context);
        for (Object obj : ts1.G(context, new v2((byte) 16))) {
            if (((Context) obj) instanceof Activity) {
                this.d = (Activity) obj;
                this.g = new c31(this);
                this.h = true;
                NavigatorProvider navigatorProvider = this.b.t;
                navigatorProvider.addNavigator(new NavGraphNavigator(navigatorProvider));
                this.b.t.addNavigator(new a(this.a));
                this.i = new j02(new z21(this, (byte) 1));
            }
        }
        obj = null;
        this.d = (Activity) obj;
        this.g = new c31(this);
        this.h = true;
        NavigatorProvider navigatorProvider2 = this.b.t;
        navigatorProvider2.addNavigator(new NavGraphNavigator(navigatorProvider2));
        this.b.t.addNavigator(new a(this.a));
        this.i = new j02(new z21(this, (byte) 1));
    }

    public static void b(NavDeepLinkRequest navDeepLinkRequest, Bundle bundle) {
        Intent intent = new Intent();
        intent.setDataAndType(navDeepLinkRequest.getUri(), navDeepLinkRequest.getMimeType());
        intent.setAction(navDeepLinkRequest.getAction());
        bundle.putParcelable(KEY_DEEP_LINK_INTENT, intent);
    }

    public static final void enableDeepLinkSaveState(boolean z) {
        Companion.getClass();
        j = z;
    }

    public final int a() {
        cb cbVar = this.b.f;
        int i = 0;
        if (cbVar != null && cbVar.isEmpty()) {
            return 0;
        }
        Iterator it = cbVar.iterator();
        while (it.hasNext()) {
            if (!(((NavBackStackEntry) it.next()).getDestination() instanceof NavGraph) && (i = i + 1) < 0) {
                throw new ArithmeticException("Count overflow has happened.");
            }
        }
        return i;
    }

    public void addOnDestinationChangedListener(OnDestinationChangedListener onDestinationChangedListener) {
        onDestinationChangedListener.getClass();
        i31 i31Var = this.b;
        i31Var.getClass();
        i31Var.q.add(onDestinationChangedListener);
        cb cbVar = i31Var.f;
        if (cbVar.isEmpty()) {
            return;
        }
        NavBackStackEntry navBackStackEntry = (NavBackStackEntry) cbVar.last();
        onDestinationChangedListener.onDestinationChanged(i31Var.a, navBackStackEntry.getDestination(), navBackStackEntry.getArguments());
    }

    public final <T> boolean clearBackStack(KClass<T> kClass) {
        kClass.getClass();
        i31 i31Var = this.b;
        i31Var.getClass();
        return i31Var.b(dn1.a(ia3.g(kClass))) && i31Var.d();
    }

    public NavDeepLinkBuilder createDeepLink() {
        return new NavDeepLinkBuilder(this);
    }

    /* JADX WARN: Code duplicated, block: B:7:0x000c  */
    public void enableOnBackPressed(boolean z) {
        boolean z2;
        this.h = z;
        if (z) {
            z2 = a() > 1;
        }
        this.g.setEnabled(z2);
    }

    public final NavDestination findDestination(String str) {
        str.getClass();
        return this.b.h(str);
    }

    public final NavDestination findDestinationComprehensive(NavDestination navDestination, int i, boolean z, NavDestination navDestination2) {
        navDestination.getClass();
        this.b.getClass();
        return i31.i(i, navDestination, z, navDestination2);
    }

    public final <T> NavBackStackEntry getBackStackEntry(KClass<T> kClass) {
        Object objPrevious;
        kClass.getClass();
        i31 i31Var = this.b;
        i31Var.getClass();
        int iA = dn1.a(ia3.g(kClass));
        if (i31.i(iA, i31Var.n(), true, null) == null) {
            kq0.r("Destination with route ", kClass.getSimpleName(), " cannot be found in navigation graph ", i31Var.n());
            return null;
        }
        List list = (List) i31Var.h.a.getValue();
        ListIterator listIterator = list.listIterator(list.size());
        do {
            if (!listIterator.hasPrevious()) {
                objPrevious = null;
                break;
            }
            objPrevious = listIterator.previous();
        } while (((NavBackStackEntry) objPrevious).getDestination().getId() != iA);
        NavBackStackEntry navBackStackEntry = (NavBackStackEntry) objPrevious;
        if (navBackStackEntry != null) {
            return navBackStackEntry;
        }
        kq0.r("No destination with route ", kClass.getSimpleName(), " is on the NavController's back stack. The current destination is ", i31Var.m());
        return null;
    }

    public final Context getContext() {
        return this.a;
    }

    public final StateFlow<List<NavBackStackEntry>> getCurrentBackStack() {
        return this.b.h;
    }

    public NavBackStackEntry getCurrentBackStackEntry() {
        return (NavBackStackEntry) this.b.f.j();
    }

    public final Flow<NavBackStackEntry> getCurrentBackStackEntryFlow() {
        return new bj1(this.b.A);
    }

    public NavDestination getCurrentDestination() {
        return this.b.m();
    }

    public NavGraph getGraph() {
        return this.b.n();
    }

    public NavInflater getNavInflater() {
        return (NavInflater) this.i.getValue();
    }

    public NavigatorProvider getNavigatorProvider() {
        return this.b.t;
    }

    public NavBackStackEntry getPreviousBackStackEntry() {
        Object next;
        Iterator it = uo.R(this.b.f).iterator();
        if (it.hasNext()) {
            it.next();
        }
        Iterator it2 = ((fr) ts1.F(it)).iterator();
        while (it2.hasNext()) {
            next = it2.next();
            if (!(((NavBackStackEntry) next).getDestination() instanceof NavGraph)) {
                return (NavBackStackEntry) next;
            }
        }
        next = null;
        return (NavBackStackEntry) next;
    }

    public ViewModelStoreOwner getViewModelStoreOwner(int i) {
        i31 i31Var = this.b;
        if (i31Var.p == null) {
            my1.k("You must call setViewModelStore() before calling getViewModelStoreOwner().");
            return null;
        }
        NavBackStackEntry navBackStackEntryK = i31Var.k(i);
        if (navBackStackEntryK.getDestination() instanceof NavGraph) {
            return navBackStackEntryK;
        }
        p5.i(b2.k(i, "No NavGraph with ID ", " is on the NavController's back stack"));
        return null;
    }

    public final StateFlow<List<NavBackStackEntry>> getVisibleEntries() {
        return this.b.j;
    }

    public boolean handleDeepLink(Intent intent) {
        int[] intArray;
        NavGraph navGraphP;
        NavDestination.DeepLinkMatch deepLinkMatchMatchDeepLinkComprehensive;
        Bundle bundle;
        NavDestination navDestinationFindNode;
        NavGraph navGraph;
        if (intent != null) {
            Bundle extras = intent.getExtras();
            String strA = null;
            if (extras != null) {
                try {
                    intArray = extras.getIntArray(KEY_DEEP_LINK_IDS);
                } catch (Exception e) {
                    Log.e(i31.TAG, "handleDeepLink() could not extract deepLink from " + intent, e);
                    intArray = null;
                }
            } else {
                intArray = null;
            }
            ArrayList parcelableArrayList = extras != null ? extras.getParcelableArrayList(KEY_DEEP_LINK_ARGS) : null;
            z40.INSTANCE.getClass();
            Bundle bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
            Bundle bundle2 = extras != null ? extras.getBundle(KEY_DEEP_LINK_EXTRAS) : null;
            if (bundle2 != null) {
                bundleA.putAll(bundle2);
            }
            i31 i31Var = this.b;
            if ((intArray == null || intArray.length == 0) && (deepLinkMatchMatchDeepLinkComprehensive = (navGraphP = i31Var.p()).matchDeepLinkComprehensive(new NavDeepLinkRequest(intent.getData(), intent.getAction(), intent.getType()), true, true, navGraphP)) != null) {
                NavDestination destination = deepLinkMatchMatchDeepLinkComprehensive.getDestination();
                int[] iArrBuildDeepLinkIds = destination.buildDeepLinkIds(null);
                Bundle bundleAddInDefaultArgs = destination.addInDefaultArgs(deepLinkMatchMatchDeepLinkComprehensive.getMatchingArgs());
                if (bundleAddInDefaultArgs != null) {
                    bundleA.putAll(bundleAddInDefaultArgs);
                }
                intArray = iArrBuildDeepLinkIds;
                parcelableArrayList = null;
            }
            if (intArray != null && intArray.length != 0) {
                i31Var.getClass();
                NavGraph navGraph2 = i31Var.c;
                int length = intArray.length;
                for (int i = 0; i < length; i++) {
                    int i2 = intArray[i];
                    if (i == 0) {
                        NavGraph navGraph3 = i31Var.c;
                        navGraph3.getClass();
                        navDestinationFindNode = navGraph3.getId() == i2 ? i31Var.c : null;
                    } else {
                        navGraph2.getClass();
                        navDestinationFindNode = navGraph2.findNode(i2);
                    }
                    if (navDestinationFindNode == null) {
                        u31 u31Var = NavDestination.Companion;
                        NavContext navContext = i31Var.a.c;
                        u31Var.getClass();
                        strA = u31.a(navContext, i2);
                        break;
                    }
                    if (i != intArray.length - 1 && (navDestinationFindNode instanceof NavGraph)) {
                        while (true) {
                            navGraph = (NavGraph) navDestinationFindNode;
                            navGraph.getClass();
                            if (!(navGraph.findNode(navGraph.getStartDestinationId()) instanceof NavGraph)) {
                                break;
                            }
                            navDestinationFindNode = navGraph.findNode(navGraph.getStartDestinationId());
                        }
                        navGraph2 = navGraph;
                    }
                }
                if (strA != null) {
                    du0.Companion.getClass();
                    Log.i(i31.TAG, "Could not find destination " + strA + " in the navigation graph, ignoring the deep link from " + intent);
                    return false;
                }
                bundleA.putParcelable(KEY_DEEP_LINK_INTENT, intent);
                int length2 = intArray.length;
                Bundle[] bundleArr = new Bundle[length2];
                for (int i3 = 0; i3 < length2; i3++) {
                    z40.INSTANCE.getClass();
                    Bundle bundleA2 = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
                    bundleA2.putAll(bundleA);
                    if (parcelableArrayList != null && (bundle = (Bundle) parcelableArrayList.get(i3)) != null) {
                        bundleA2.putAll(bundle);
                    }
                    bundleArr[i3] = bundleA2;
                }
                int flags = intent.getFlags();
                int i4 = 268435456 & flags;
                if (i4 == 0 || (flags & AccessibilityNodeInfoCompat.ACTION_PASTE) != 0) {
                    return handleDeepLink(intArray, bundleArr, i4 != 0);
                }
                intent.addFlags(AccessibilityNodeInfoCompat.ACTION_PASTE);
                TaskStackBuilder taskStackBuilderAddNextIntentWithParentStack = TaskStackBuilder.create(this.a).addNextIntentWithParentStack(intent);
                taskStackBuilderAddNextIntentWithParentStack.getClass();
                taskStackBuilderAddNextIntentWithParentStack.startActivities();
                Activity activity = this.d;
                if (activity != null) {
                    activity.finish();
                    activity.overridePendingTransition(0, 0);
                }
                return true;
            }
        }
        return false;
    }

    /* JADX WARN: Code duplicated, block: B:17:0x004e A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:18:0x0050  */
    /* JADX WARN: Code duplicated, block: B:41:0x00c2  */
    /* JADX WARN: Code duplicated, block: B:43:0x00c8  */
    /* JADX WARN: Code duplicated, block: B:45:0x00d7  */
    /* JADX WARN: Code duplicated, block: B:47:0x00dd  */
    /* JADX WARN: Code duplicated, block: B:49:0x0100  */
    /* JADX WARN: Code duplicated, block: B:51:0x0104  */
    public void navigate(int i, Bundle bundle, NavOptions navOptions, Navigator.Extras extras) {
        int destinationId;
        Bundle bundleA;
        NavDestination navDestinationFindDestination;
        NavContext navContext;
        String strA;
        i31 i31Var = this.b;
        NavDestination destination = i31Var.f.isEmpty() ? i31Var.c : ((NavBackStackEntry) i31Var.f.last()).getDestination();
        if (destination == null) {
            throw new IllegalStateException("No current destination found. Ensure a navigation graph has been set for NavController " + this + '.');
        }
        NavAction action = destination.getAction(i);
        if (action != null) {
            if (navOptions == null) {
                navOptions = action.getNavOptions();
            }
            destinationId = action.getDestinationId();
            Bundle defaultArguments = action.getDefaultArguments();
            if (defaultArguments != null) {
                z40.INSTANCE.getClass();
                bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
                bundleA.putAll(defaultArguments);
            }
            if (bundle != null) {
                if (bundleA == null) {
                    z40.INSTANCE.getClass();
                    bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
                }
                bundleA.putAll(bundle);
            }
            if (destinationId != 0 && navOptions != null && (navOptions.getPopUpToId() != -1 || navOptions.getPopUpToRoute() != null || navOptions.getPopUpToRouteClass() != null)) {
                if (navOptions.getPopUpToRoute() != null) {
                    String popUpToRoute = navOptions.getPopUpToRoute();
                    popUpToRoute.getClass();
                    popBackStack(popUpToRoute, navOptions.isPopUpToInclusive(), false);
                    return;
                } else if (navOptions.getPopUpToRouteClass() != null) {
                    KClass<?> popUpToRouteClass = navOptions.getPopUpToRouteClass();
                    popUpToRouteClass.getClass();
                    popBackStack(dn1.a(ia3.g(popUpToRouteClass)), navOptions.isPopUpToInclusive());
                    return;
                } else {
                    if (navOptions.getPopUpToId() != -1) {
                        popBackStack(navOptions.getPopUpToId(), navOptions.isPopUpToInclusive());
                        return;
                    }
                    return;
                }
            }
            if (destinationId != 0) {
                jj1.h("Destination id == 0 can only be used in conjunction with a valid navOptions.popUpTo");
                return;
            }
            navDestinationFindDestination = findDestination(destinationId, null);
            if (navDestinationFindDestination == null) {
                navigate(navDestinationFindDestination, bundleA, navOptions, extras);
                return;
            }
            NavDestination.Companion.getClass();
            navContext = this.c;
            strA = u31.a(navContext, destinationId);
            if (action == null) {
                cs.i("Navigation action/destination ", strA, " cannot be found from the current destination ", destination);
                return;
            }
            StringBuilder sbV = b2.v("Navigation destination ", strA, " referenced from action ");
            sbV.append(u31.a(navContext, i));
            sbV.append(" cannot be found from the current destination ");
            sbV.append(destination);
            throw new IllegalArgumentException(sbV.toString().toString());
        }
        destinationId = i;
        bundleA = null;
        if (bundle != null) {
            if (bundleA == null) {
                z40.INSTANCE.getClass();
                bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
            }
            bundleA.putAll(bundle);
        }
        if (destinationId != 0) {
        }
        if (destinationId != 0) {
            jj1.h("Destination id == 0 can only be used in conjunction with a valid navOptions.popUpTo");
            return;
        }
        navDestinationFindDestination = findDestination(destinationId, null);
        if (navDestinationFindDestination == null) {
            navigate(navDestinationFindDestination, bundleA, navOptions, extras);
            return;
        }
        NavDestination.Companion.getClass();
        navContext = this.c;
        strA = u31.a(navContext, destinationId);
        if (action == null) {
            cs.i("Navigation action/destination ", strA, " cannot be found from the current destination ", destination);
            return;
        }
        StringBuilder sbV2 = b2.v("Navigation destination ", strA, " referenced from action ");
        sbV2.append(u31.a(navContext, i));
        sbV2.append(" cannot be found from the current destination ");
        sbV2.append(destination);
        throw new IllegalArgumentException(sbV2.toString().toString());
    }

    public boolean navigateUp() {
        Bundle bundleAddInDefaultArgs;
        Intent intent;
        if (a() != 1) {
            return popBackStack();
        }
        Activity activity = this.d;
        Bundle extras = (activity == null || (intent = activity.getIntent()) == null) ? null : intent.getExtras();
        int i = 0;
        if ((extras != null ? extras.getIntArray(KEY_DEEP_LINK_IDS) : null) == null) {
            NavDestination currentDestination = getCurrentDestination();
            currentDestination.getClass();
            int id = currentDestination.getId();
            for (NavGraph parent = currentDestination.getParent(); parent != null; parent = parent.getParent()) {
                if (parent.getStartDestinationId() != id) {
                    z40.INSTANCE.getClass();
                    Bundle bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
                    if (activity != null && activity.getIntent() != null && activity.getIntent().getData() != null) {
                        Intent intent2 = activity.getIntent();
                        intent2.getClass();
                        bundleA.putParcelable(KEY_DEEP_LINK_INTENT, intent2);
                        NavGraph navGraphP = this.b.p();
                        Intent intent3 = activity.getIntent();
                        intent3.getClass();
                        NavDestination.DeepLinkMatch deepLinkMatchMatchDeepLinkComprehensive = navGraphP.matchDeepLinkComprehensive(new NavDeepLinkRequest(intent3.getData(), intent3.getAction(), intent3.getType()), true, true, navGraphP);
                        if ((deepLinkMatchMatchDeepLinkComprehensive != null ? deepLinkMatchMatchDeepLinkComprehensive.getMatchingArgs() : null) != null && (bundleAddInDefaultArgs = deepLinkMatchMatchDeepLinkComprehensive.getDestination().addInDefaultArgs(deepLinkMatchMatchDeepLinkComprehensive.getMatchingArgs())) != null) {
                            bundleA.putAll(bundleAddInDefaultArgs);
                        }
                    }
                    new NavDeepLinkBuilder(this).setDestination(parent.getId(), (Bundle) null).setArguments(bundleA).createTaskStackBuilder().startActivities();
                    if (activity != null) {
                        activity.finish();
                    }
                    return true;
                }
                id = parent.getId();
            }
        } else if (this.e) {
            activity.getClass();
            Intent intent4 = activity.getIntent();
            Bundle extras2 = intent4.getExtras();
            extras2.getClass();
            int[] intArray = extras2.getIntArray(KEY_DEEP_LINK_IDS);
            intArray.getClass();
            ArrayList arrayList = new ArrayList(intArray.length);
            for (int i2 : intArray) {
                arrayList.add(Integer.valueOf(i2));
            }
            ArrayList parcelableArrayList = extras2.getParcelableArrayList(KEY_DEEP_LINK_ARGS);
            if (arrayList.size() >= 2) {
                int iIntValue = ((Number) ap.C(arrayList)).intValue();
                if (parcelableArrayList != null) {
                }
                NavDestination navDestinationFindDestinationComprehensive = findDestinationComprehensive(getGraph(), iIntValue, false, null);
                if (navDestinationFindDestinationComprehensive instanceof NavGraph) {
                    NavGraph.Companion.getClass();
                    iIntValue = x31.a((NavGraph) navDestinationFindDestinationComprehensive).getId();
                }
                NavDestination currentDestination2 = getCurrentDestination();
                if (currentDestination2 != null && iIntValue == currentDestination2.getId()) {
                    NavDeepLinkBuilder navDeepLinkBuilderCreateDeepLink = createDeepLink();
                    z40.INSTANCE.getClass();
                    Bundle bundleA2 = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
                    bundleA2.putParcelable(KEY_DEEP_LINK_INTENT, intent4);
                    Bundle bundle = extras2.getBundle(KEY_DEEP_LINK_EXTRAS);
                    if (bundle != null) {
                        bundleA2.putAll(bundle);
                    }
                    navDeepLinkBuilderCreateDeepLink.setArguments(bundleA2);
                    int size = arrayList.size();
                    int i3 = 0;
                    while (i3 < size) {
                        Object obj = arrayList.get(i3);
                        i3++;
                        int i4 = i + 1;
                        if (i < 0) {
                            vo.q();
                            throw null;
                        }
                        navDeepLinkBuilderCreateDeepLink.addDestination(((Number) obj).intValue(), parcelableArrayList != null ? (Bundle) parcelableArrayList.get(i) : null);
                        i = i4;
                    }
                    navDeepLinkBuilderCreateDeepLink.createTaskStackBuilder().startActivities();
                    activity.finish();
                    return true;
                }
            }
        }
        return false;
    }

    public final <T> boolean popBackStack(KClass<T> kClass, boolean z, boolean z2) {
        kClass.getClass();
        i31 i31Var = this.b;
        i31Var.getClass();
        int iA = dn1.a(ia3.g(kClass));
        if (i31.i(iA, i31Var.n(), true, null) != null) {
            return i31Var.v(iA, z, z2);
        }
        kq0.r("Destination with route ", kClass.getSimpleName(), " cannot be found in navigation graph ", i31Var.n());
        return false;
    }

    public void removeOnDestinationChangedListener(OnDestinationChangedListener onDestinationChangedListener) {
        onDestinationChangedListener.getClass();
        i31 i31Var = this.b;
        i31Var.getClass();
        i31Var.q.remove(onDestinationChangedListener);
    }

    /* JADX WARN: Multi-variable type inference failed */
    public void restoreState(Bundle bundle) throws Throwable {
        Bundle bundle2;
        Bundle[] bundleArr;
        Throwable th;
        if (bundle != null) {
            bundle.setClassLoader(this.a.getClassLoader());
        }
        i31 i31Var = this.b;
        LinkedHashMap linkedHashMap = i31Var.n;
        Throwable th2 = null;
        if (bundle == null) {
            th = null;
        } else {
            if (bundle.containsKey("android-support-nav:controller:navigatorState")) {
                bundle2 = bundle.getBundle("android-support-nav:controller:navigatorState");
                if (bundle2 == null) {
                    pw2.g("android-support-nav:controller:navigatorState");
                    throw null;
                }
            } else {
                bundle2 = null;
            }
            i31Var.d = bundle2;
            if (bundle.containsKey("android-support-nav:controller:backStack")) {
                ArrayList arrayListM = d72.m(d72.j(pj1.a(Bundle.class)), bundle, "android-support-nav:controller:backStack");
                if (arrayListM == null) {
                    pw2.g("android-support-nav:controller:backStack");
                    throw null;
                }
                bundleArr = (Bundle[]) arrayListM.toArray(new Bundle[0]);
            } else {
                bundleArr = null;
            }
            i31Var.e = bundleArr;
            linkedHashMap.clear();
            if (bundle.containsKey("android-support-nav:controller:backStackDestIds") && bundle.containsKey("android-support-nav:controller:backStackIds")) {
                int[] intArray = bundle.getIntArray("android-support-nav:controller:backStackDestIds");
                if (intArray == null) {
                    pw2.g("android-support-nav:controller:backStackDestIds");
                    throw null;
                }
                ArrayList<String> stringArrayList = bundle.getStringArrayList("android-support-nav:controller:backStackIds");
                if (stringArrayList == null) {
                    pw2.g("android-support-nav:controller:backStackIds");
                    throw null;
                }
                int length = intArray.length;
                int i = 0;
                int i2 = 0;
                while (i < length) {
                    int i3 = i2 + 1;
                    Throwable th3 = th2;
                    i31Var.m.put(Integer.valueOf(intArray[i]), !im0.c(stringArrayList.get(i2), "") ? (String) stringArrayList.get(i2) : th3);
                    i++;
                    i2 = i3;
                    th2 = th3;
                }
            }
            th = th2;
            if (bundle.containsKey("android-support-nav:controller:backStackStates")) {
                ArrayList<String> stringArrayList2 = bundle.getStringArrayList("android-support-nav:controller:backStackStates");
                if (stringArrayList2 == null) {
                    pw2.g("android-support-nav:controller:backStackStates");
                    throw th;
                }
                int size = stringArrayList2.size();
                int i4 = 0;
                while (i4 < size) {
                    String str = stringArrayList2.get(i4);
                    i4++;
                    String str2 = str;
                    if (bundle.containsKey("android-support-nav:controller:backStackStates:" + str2)) {
                        String strP = b2.p("android-support-nav:controller:backStackStates:", str2);
                        ArrayList arrayListM2 = d72.m(d72.j(pj1.a(Bundle.class)), bundle, strP);
                        if (arrayListM2 == null) {
                            pw2.g(strP);
                            throw th;
                        }
                        cb cbVar = new cb(arrayListM2.size());
                        int size2 = arrayListM2.size();
                        int i5 = 0;
                        while (i5 < size2) {
                            Object obj = arrayListM2.get(i5);
                            i5++;
                            cbVar.addLast(new w21((Bundle) obj));
                        }
                        linkedHashMap.put(str2, cbVar);
                    }
                }
            }
        }
        if (bundle != null) {
            boolean z = bundle.getBoolean(KEY_DEEP_LINK_HANDLED, false);
            Boolean boolValueOf = (z || !bundle.getBoolean(KEY_DEEP_LINK_HANDLED, true)) ? Boolean.valueOf(z) : th;
            this.e = boolValueOf != 0 ? boolValueOf.booleanValue() : false;
        }
    }

    public Bundle saveState() {
        Bundle bundleA;
        LinkedHashMap linkedHashMap;
        i31 i31Var = this.b;
        LinkedHashMap linkedHashMap2 = i31Var.n;
        cb<NavBackStackEntry> cbVar = i31Var.f;
        LinkedHashMap linkedHashMap3 = i31Var.m;
        ArrayList arrayList = new ArrayList();
        z40.INSTANCE.getClass();
        Bundle bundleA2 = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
        for (Map.Entry<String, Navigator<? extends NavDestination>> entry : i31Var.t.getNavigators().entrySet()) {
            String key = entry.getKey();
            Bundle bundleOnSaveState = entry.getValue().onSaveState();
            if (bundleOnSaveState != null) {
                arrayList.add(key);
                key.getClass();
                bundleA2.putBundle(key, bundleOnSaveState);
            }
        }
        if (arrayList.isEmpty()) {
            bundleA = null;
        } else {
            z40.INSTANCE.getClass();
            bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
            e03.o("android-support-nav:controller:navigatorState:names", bundleA2, arrayList);
            bundleA.putBundle("android-support-nav:controller:navigatorState", bundleA2);
        }
        if (cbVar.isEmpty()) {
            linkedHashMap = linkedHashMap2;
        } else {
            if (bundleA == null) {
                z40.INSTANCE.getClass();
                bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
            }
            ArrayList<? extends Parcelable> arrayList2 = new ArrayList<>();
            for (NavBackStackEntry navBackStackEntry : cbVar) {
                navBackStackEntry.getClass();
                int id = navBackStackEntry.getDestination().getId();
                String id2 = navBackStackEntry.getId();
                Bundle arguments = navBackStackEntry.getArguments();
                z40 z40Var = z40.INSTANCE;
                z40Var.getClass();
                LinkedHashMap linkedHashMap4 = linkedHashMap2;
                Bundle bundleA3 = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
                navBackStackEntry.saveState(bundleA3);
                z40Var.getClass();
                Bundle bundleA4 = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
                id2.getClass();
                bundleA4.putString(y21.KEY_ID, id2);
                bundleA4.putInt(y21.KEY_DESTINATION_ID, id);
                if (arguments == null) {
                    arguments = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
                }
                bundleA4.putBundle(y21.KEY_ARGS, arguments);
                bundleA4.putBundle(y21.KEY_SAVED_STATE, bundleA3);
                arrayList2.add(bundleA4);
                linkedHashMap2 = linkedHashMap4;
            }
            linkedHashMap = linkedHashMap2;
            bundleA.putParcelableArrayList("android-support-nav:controller:backStack", arrayList2);
        }
        if (!linkedHashMap3.isEmpty()) {
            if (bundleA == null) {
                z40.INSTANCE.getClass();
                bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
            }
            int[] iArr = new int[linkedHashMap3.size()];
            ArrayList arrayList3 = new ArrayList();
            int i = 0;
            for (Map.Entry entry2 : linkedHashMap3.entrySet()) {
                int iIntValue = ((Number) entry2.getKey()).intValue();
                String str = (String) entry2.getValue();
                int i2 = i + 1;
                iArr[i] = iIntValue;
                if (str == null) {
                    str = "";
                }
                arrayList3.add(str);
                i = i2;
            }
            bundleA.putIntArray("android-support-nav:controller:backStackDestIds", iArr);
            e03.o("android-support-nav:controller:backStackIds", bundleA, arrayList3);
        }
        if (!linkedHashMap.isEmpty()) {
            if (bundleA == null) {
                z40.INSTANCE.getClass();
                bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
            }
            ArrayList arrayList4 = new ArrayList();
            for (Map.Entry entry3 : linkedHashMap.entrySet()) {
                String str2 = (String) entry3.getKey();
                cb cbVar2 = (cb) entry3.getValue();
                arrayList4.add(str2);
                ArrayList<? extends Parcelable> arrayList5 = new ArrayList<>();
                Iterator it = cbVar2.iterator();
                while (it.hasNext()) {
                    y21 y21Var = ((w21) it.next()).a;
                    z40.INSTANCE.getClass();
                    Bundle bundleA5 = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
                    String str3 = y21Var.a;
                    str3.getClass();
                    bundleA5.putString(y21.KEY_ID, str3);
                    bundleA5.putInt(y21.KEY_DESTINATION_ID, y21Var.b);
                    Bundle bundleA6 = y21Var.c;
                    if (bundleA6 == null) {
                        bundleA6 = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
                    }
                    bundleA5.putBundle(y21.KEY_ARGS, bundleA6);
                    bundleA5.putBundle(y21.KEY_SAVED_STATE, y21Var.d);
                    arrayList5.add(bundleA5);
                }
                bundleA.putParcelableArrayList("android-support-nav:controller:backStackStates:" + str2, arrayList5);
            }
            e03.o("android-support-nav:controller:backStackStates", bundleA, arrayList4);
        }
        if (this.e) {
            if (bundleA == null) {
                z40.INSTANCE.getClass();
                bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
            }
            bundleA.putBoolean(KEY_DEEP_LINK_HANDLED, this.e);
        }
        return bundleA;
    }

    public void setGraph(int i) {
        this.b.C(getNavInflater().inflate(i), null);
    }

    public void setLifecycleOwner(LifecycleOwner lifecycleOwner) {
        Lifecycle lifecycle;
        lifecycleOwner.getClass();
        i31 i31Var = this.b;
        fd0 fd0Var = i31Var.s;
        if (lifecycleOwner.equals(i31Var.o)) {
            return;
        }
        LifecycleOwner lifecycleOwner2 = i31Var.o;
        if (lifecycleOwner2 != null && (lifecycle = lifecycleOwner2.getLifecycle()) != null) {
            lifecycle.removeObserver(fd0Var);
        }
        i31Var.o = lifecycleOwner;
        lifecycleOwner.getLifecycle().addObserver(fd0Var);
    }

    public void setNavigatorProvider(NavigatorProvider navigatorProvider) {
        navigatorProvider.getClass();
        i31 i31Var = this.b;
        i31Var.getClass();
        if (i31Var.f.isEmpty()) {
            i31Var.t = navigatorProvider;
        } else {
            my1.k("NavigatorProvider must be set before setGraph call");
        }
    }

    public void setOnBackPressedDispatcher(OnBackPressedDispatcher onBackPressedDispatcher) throws Exception {
        onBackPressedDispatcher.getClass();
        if (onBackPressedDispatcher != this.f) {
            i31 i31Var = this.b;
            LifecycleOwner lifecycleOwner = i31Var.o;
            fd0 fd0Var = i31Var.s;
            if (lifecycleOwner == null) {
                my1.k("You must call setLifecycleOwner() before calling setOnBackPressedDispatcher()");
                return;
            }
            c31 c31Var = this.g;
            c31Var.remove();
            this.f = onBackPressedDispatcher;
            onBackPressedDispatcher.addCallback(lifecycleOwner, c31Var);
            Lifecycle lifecycle = lifecycleOwner.getLifecycle();
            lifecycle.removeObserver(fd0Var);
            lifecycle.addObserver(fd0Var);
        }
    }

    public void setViewModelStore(ViewModelStore viewModelStore) {
        viewModelStore.getClass();
        i31 i31Var = this.b;
        i31Var.getClass();
        k31 k31Var = i31Var.p;
        k31.Companion.getClass();
        d0 d0Var = ViewModelProvider.Companion;
        xk0 xk0Var = l31.a;
        androidx.lifecycle.viewmodel.b bVar = androidx.lifecycle.viewmodel.b.INSTANCE;
        d0Var.getClass();
        xk0Var.getClass();
        bVar.getClass();
        if (im0.c(k31Var, (k31) new ViewModelProvider(viewModelStore, xk0Var, bVar).get(pj1.a(k31.class)))) {
            return;
        }
        if (!i31Var.f.isEmpty()) {
            my1.k("ViewModelStore should be set before setGraph call");
            return;
        }
        d0Var.getClass();
        xk0Var.getClass();
        bVar.getClass();
        i31Var.p = (k31) new ViewModelProvider(viewModelStore, xk0Var, bVar).get(pj1.a(k31.class));
    }

    public final NavDestination findDestination(int i, NavDestination navDestination) {
        return this.b.g(i, navDestination);
    }

    public void setGraph(NavGraph navGraph) {
        navGraph.getClass();
        i31 i31Var = this.b;
        i31Var.getClass();
        i31Var.C(navGraph, null);
    }

    public void setGraph(int i, Bundle bundle) {
        this.b.C(getNavInflater().inflate(i), bundle);
    }

    public void setGraph(NavGraph navGraph, Bundle bundle) {
        navGraph.getClass();
        this.b.C(navGraph, bundle);
    }

    public final boolean clearBackStack(String str) {
        str.getClass();
        i31 i31Var = this.b;
        i31Var.getClass();
        return i31Var.c(str) && i31Var.d();
    }

    public final <T> boolean clearBackStack() {
        im0.u();
        throw null;
    }

    public final <T> boolean clearBackStack(T t) {
        t.getClass();
        i31 i31Var = this.b;
        i31Var.getClass();
        return i31Var.c(i31Var.j(t)) && i31Var.d();
    }

    public final boolean clearBackStack(int i) {
        i31 i31Var = this.b;
        return i31Var.b(i) && i31Var.d();
    }

    public final <T> boolean popBackStack(boolean z) {
        im0.u();
        throw null;
    }

    public final <T> boolean popBackStack(boolean z, boolean z2) {
        im0.u();
        throw null;
    }

    public boolean popBackStack(int i, boolean z, boolean z2) {
        return this.b.v(i, z, z2);
    }

    public final boolean popBackStack(String str, boolean z) {
        str.getClass();
        return popBackStack(str, z, false);
    }

    public final boolean popBackStack(String str, boolean z, boolean z2) {
        str.getClass();
        i31 i31Var = this.b;
        i31Var.getClass();
        return i31Var.x(str, z, z2) && i31Var.d();
    }

    public final <T> boolean popBackStack(KClass<T> kClass, boolean z) {
        kClass.getClass();
        return popBackStack((KClass) kClass, z, false);
    }

    public boolean popBackStack(int i, boolean z) {
        return this.b.v(i, z, false);
    }

    public final <T> boolean popBackStack(T t, boolean z) {
        t.getClass();
        return popBackStack((Object) t, z, false);
    }

    public final <T> boolean popBackStack(T t, boolean z, boolean z2) {
        t.getClass();
        i31 i31Var = this.b;
        i31Var.getClass();
        return i31Var.x(i31Var.j(t), z, z2) && i31Var.d();
    }

    public boolean popBackStack() {
        i31 i31Var = this.b;
        if (i31Var.f.isEmpty()) {
            return false;
        }
        NavDestination navDestinationM = i31Var.m();
        navDestinationM.getClass();
        return i31Var.v(navDestinationM.getId(), true, false);
    }

    public NavBackStackEntry getBackStackEntry(int i) {
        return this.b.k(i);
    }

    public final NavBackStackEntry getBackStackEntry(String str) {
        str.getClass();
        return this.b.l(str);
    }

    public final <T> NavBackStackEntry getBackStackEntry() {
        im0.u();
        throw null;
    }

    public final <T> NavBackStackEntry getBackStackEntry(T t) {
        t.getClass();
        i31 i31Var = this.b;
        i31Var.getClass();
        return i31Var.l(i31Var.j(t));
    }

    public void navigate(int i) {
        navigate(i, (Bundle) null);
    }

    public void navigate(int i, Bundle bundle) {
        navigate(i, bundle, (NavOptions) null);
    }

    public void navigate(int i, Bundle bundle, NavOptions navOptions) {
        navigate(i, bundle, navOptions, (Navigator.Extras) null);
    }

    public void navigate(Uri uri) {
        uri.getClass();
        NavDeepLinkRequest navDeepLinkRequest = new NavDeepLinkRequest(uri, null, null);
        i31 i31Var = this.b;
        i31Var.getClass();
        i31Var.s(navDeepLinkRequest, null, null);
    }

    public void navigate(Uri uri, NavOptions navOptions) {
        uri.getClass();
        NavDeepLinkRequest navDeepLinkRequest = new NavDeepLinkRequest(uri, null, null);
        i31 i31Var = this.b;
        i31Var.getClass();
        i31Var.s(navDeepLinkRequest, navOptions, null);
    }

    public void navigate(Uri uri, NavOptions navOptions, Navigator.Extras extras) {
        uri.getClass();
        NavDeepLinkRequest navDeepLinkRequest = new NavDeepLinkRequest(uri, null, null);
        i31 i31Var = this.b;
        i31Var.getClass();
        i31Var.s(navDeepLinkRequest, navOptions, null);
    }

    public void navigate(NavDeepLinkRequest navDeepLinkRequest) {
        navDeepLinkRequest.getClass();
        i31 i31Var = this.b;
        i31Var.getClass();
        i31Var.s(navDeepLinkRequest, null, null);
    }

    public void navigate(NavDeepLinkRequest navDeepLinkRequest, NavOptions navOptions) {
        navDeepLinkRequest.getClass();
        i31 i31Var = this.b;
        i31Var.getClass();
        i31Var.s(navDeepLinkRequest, navOptions, null);
    }

    public void navigate(NavDeepLinkRequest navDeepLinkRequest, NavOptions navOptions, Navigator.Extras extras) {
        navDeepLinkRequest.getClass();
        this.b.s(navDeepLinkRequest, navOptions, extras);
    }

    private final void navigate(NavDestination navDestination, Bundle bundle, NavOptions navOptions, Navigator.Extras extras) {
        this.b.t(navDestination, bundle, navOptions, extras);
    }

    public void navigate(NavDirections navDirections) {
        navDirections.getClass();
        navigate(navDirections.getActionId(), navDirections.getArguments(), (NavOptions) null);
    }

    public void navigate(NavDirections navDirections, NavOptions navOptions) {
        navDirections.getClass();
        navigate(navDirections.getActionId(), navDirections.getArguments(), navOptions);
    }

    public void navigate(NavDirections navDirections, Navigator.Extras extras) {
        navDirections.getClass();
        extras.getClass();
        navigate(navDirections.getActionId(), navDirections.getArguments(), (NavOptions) null, extras);
    }

    public final void navigate(String str, Function1<? super e41, w82> function1) {
        str.getClass();
        function1.getClass();
        i31 i31Var = this.b;
        i31Var.getClass();
        i31Var.u(str, ia3.d(function1), null);
    }

    public final void navigate(String str) {
        str.getClass();
        navigate(str, (NavOptions) null, (Navigator.Extras) null);
    }

    public final void navigate(String str, NavOptions navOptions) {
        str.getClass();
        navigate(str, navOptions, (Navigator.Extras) null);
    }

    public final void navigate(String str, NavOptions navOptions, Navigator.Extras extras) {
        str.getClass();
        this.b.u(str, navOptions, extras);
    }

    public final <T> void navigate(T t, Function1<? super e41, w82> function1) {
        t.getClass();
        function1.getClass();
        i31 i31Var = this.b;
        i31Var.getClass();
        i31Var.u(i31Var.j(t), ia3.d(function1), null);
    }

    public final <T> void navigate(T t) {
        t.getClass();
        navigate(t, (NavOptions) null, (Navigator.Extras) null);
    }

    public final <T> void navigate(T t, NavOptions navOptions) {
        t.getClass();
        navigate(t, navOptions, (Navigator.Extras) null);
    }

    public final <T> void navigate(T t, NavOptions navOptions, Navigator.Extras extras) {
        t.getClass();
        i31 i31Var = this.b;
        i31Var.u(i31Var.j(t), navOptions, extras);
    }

    public final boolean handleDeepLink(NavDeepLinkRequest navDeepLinkRequest) {
        navDeepLinkRequest.getClass();
        NavGraph navGraphP = this.b.p();
        NavDestination.DeepLinkMatch deepLinkMatchMatchDeepLinkComprehensive = navGraphP.matchDeepLinkComprehensive(navDeepLinkRequest, true, true, navGraphP);
        if (deepLinkMatchMatchDeepLinkComprehensive == null) {
            return false;
        }
        NavDestination destination = deepLinkMatchMatchDeepLinkComprehensive.getDestination();
        int[] iArrBuildDeepLinkIds = destination.buildDeepLinkIds(null);
        z40.INSTANCE.getClass();
        Bundle bundleA = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
        Bundle bundleAddInDefaultArgs = destination.addInDefaultArgs(deepLinkMatchMatchDeepLinkComprehensive.getMatchingArgs());
        if (bundleAddInDefaultArgs != null) {
            bundleA.putAll(bundleAddInDefaultArgs);
        }
        int length = iArrBuildDeepLinkIds.length;
        Bundle[] bundleArr = new Bundle[length];
        for (int i = 0; i < length; i++) {
            z40.INSTANCE.getClass();
            Bundle bundleA2 = ah2.a((z91[]) Arrays.copyOf(new z91[0], 0));
            bundleA2.putAll(bundleA);
            bundleArr[i] = bundleA2;
        }
        return handleDeepLink(iArrBuildDeepLinkIds, bundleArr, true);
    }

    /* JADX WARN: Multi-variable type inference failed */
    private final boolean handleDeepLink(int[] iArr, Bundle[] bundleArr, boolean z) {
        NavDestination navDestinationFindNode;
        i31 i31Var;
        NavGraph navGraph;
        int[] iArr2 = iArr;
        boolean z2 = false;
        NavContext navContext = this.c;
        int i = 0;
        int i2 = 1;
        i31 i31Var2 = this.b;
        if (z) {
            if (!i31Var2.f.isEmpty()) {
                NavGraph navGraph2 = i31Var2.c;
                navGraph2.getClass();
                i31Var2.w(navGraph2.getId(), true, false);
            }
            while (i < iArr2.length) {
                int i3 = iArr2[i];
                int i4 = i + 1;
                Bundle bundle = bundleArr[i];
                NavDestination navDestinationFindDestination = findDestination(i3, null);
                if (navDestinationFindDestination != null) {
                    navigate(navDestinationFindDestination, bundle, ia3.d(new kc(navDestinationFindDestination, this, (byte) 4)), (Navigator.Extras) null);
                    i = i4;
                } else {
                    NavDestination.Companion.getClass();
                    kq0.o(b2.v("Deep Linking failed: destination ", u31.a(navContext, i3), " cannot be found from the current destination "), getCurrentDestination());
                    return false;
                }
            }
            this.e = true;
            return true;
        }
        NavGraph navGraph3 = i31Var2.c;
        int length = iArr2.length;
        int i5 = 0;
        while (i5 < length) {
            int i6 = iArr2[i5];
            Bundle bundle2 = bundleArr[i5];
            if (i5 == 0) {
                navDestinationFindNode = i31Var2.c;
            } else {
                navGraph3.getClass();
                navDestinationFindNode = navGraph3.findNode(i6);
            }
            if (navDestinationFindNode != null) {
                if (i5 != iArr2.length - i2) {
                    if (navDestinationFindNode instanceof NavGraph) {
                        while (true) {
                            navGraph = (NavGraph) navDestinationFindNode;
                            navGraph.getClass();
                            if (!(navGraph.findNode(navGraph.getStartDestinationId()) instanceof NavGraph)) {
                                break;
                            }
                            navDestinationFindNode = navGraph.findNode(navGraph.getStartDestinationId());
                        }
                        z2 = z2;
                        i31Var = i31Var2;
                        length = length;
                        i5 = i5;
                        navGraph3 = navGraph;
                    } else {
                        i31Var = i31Var2;
                    }
                    i5++;
                    iArr2 = iArr;
                    z2 = z2;
                    length = length;
                    i31Var2 = i31Var;
                    i2 = 1;
                } else {
                    NavGraph navGraph4 = i31Var2.c;
                    navGraph4.getClass();
                    i31Var = i31Var2;
                    navigate(navDestinationFindNode, bundle2, new NavOptions(false, false, navGraph4.getId(), true, false, 0, 0, -1, -1), (Navigator.Extras) null);
                }
                navGraph3 = navGraph3;
                i5++;
                iArr2 = iArr;
                z2 = z2;
                length = length;
                i31Var2 = i31Var;
                i2 = 1;
            } else {
                boolean z3 = z2;
                NavDestination.Companion.getClass();
                jj1.i("Deep Linking failed: destination ", u31.a(navContext, i6), " cannot be found in graph ", navGraph3);
                return z3;
            }
        }
        boolean z4 = i2;
        this.e = z4;
        return z4;
    }
}
