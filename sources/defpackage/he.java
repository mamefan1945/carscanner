package defpackage;

import android.net.ConnectivityManager;
import android.util.Log;
import androidx.fragment.app.Fragment;
import androidx.navigation.NavBackStackEntry;
import androidx.navigation.NavigatorState;
import androidx.navigation.fragment.FragmentNavigator;
import androidx.work.Configuration;
import androidx.work.Logger;
import androidx.work.WorkRequest;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.constraints.WorkConstraintsTrackerKt;
import androidx.work.impl.constraints.controllers.BaseConstraintController;
import androidx.work.impl.constraints.d;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.UUID;
import kotlin.jvm.functions.Function0;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class he implements Function0 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;
    public final /* synthetic */ Object c;

    public /* synthetic */ he(NavBackStackEntry navBackStackEntry, NavigatorState navigatorState, FragmentNavigator fragmentNavigator, Fragment fragment) {
        this.a = (byte) 3;
        this.b = navigatorState;
        this.c = fragment;
    }

    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() {
        byte b = 1;
        switch (this.a) {
            case 0:
                ((BaseConstraintController) this.b).a.removeListener((ie) this.c);
                return w82.INSTANCE;
            case 1:
                yg2 yg2Var = (yg2) this.b;
                UUID uuid = (UUID) this.c;
                WorkDatabase workDatabase = yg2Var.c;
                workDatabase.getClass();
                workDatabase.runInTransaction(new e8(yg2Var, uuid, b));
                ar1.b(yg2Var.b, workDatabase, yg2Var.e);
                return w82.INSTANCE;
            case 2:
                h60 h60Var = (h60) this.b;
                String str = (String) this.c;
                Enum[] enumArr = h60Var.a;
                f60 f60Var = new f60(str, enumArr.length);
                for (Enum r0 : enumArr) {
                    String strName = r0.name();
                    strName.getClass();
                    String[] strArr = f60Var.e;
                    int i = f60Var.d + 1;
                    f60Var.d = i;
                    strArr[i] = strName;
                    f60Var.g[i] = false;
                    f60Var.f[i] = null;
                    if (i == f60Var.c - 1) {
                        HashMap map = new HashMap();
                        int length = strArr.length;
                        for (int i2 = 0; i2 < length; i2++) {
                            map.put(strArr[i2], Integer.valueOf(i2));
                        }
                        f60Var.h = map;
                    }
                }
                return f60Var;
            case 3:
                NavigatorState navigatorState = (NavigatorState) this.b;
                Fragment fragment = (Fragment) this.c;
                for (NavBackStackEntry navBackStackEntry : navigatorState.getTransitionsInProgress().getValue()) {
                    if (FragmentNavigator.d()) {
                        Log.v("FragmentNavigator", "Marking transition complete for entry " + navBackStackEntry + " due to fragment " + fragment + " viewmodel being cleared");
                    }
                    navigatorState.markTransitionComplete(navBackStackEntry);
                }
                return w82.INSTANCE;
            case 4:
                kc kcVar = (kc) this.b;
                ConnectivityManager connectivityManager = (ConnectivityManager) this.c;
                synchronized (d.a) {
                    LinkedHashMap linkedHashMap = d.b;
                    linkedHashMap.remove(kcVar);
                    if (linkedHashMap.isEmpty()) {
                        Logger.get().debug(WorkConstraintsTrackerKt.a, "NetworkRequestConstraintController unregister shared callback");
                        connectivityManager.unregisterNetworkCallback(d.INSTANCE);
                        d.c = null;
                        d.d = false;
                    }
                    break;
                }
                return w82.INSTANCE;
            case 5:
                return ((Function1) this.b).invoke((WorkDatabase) this.c);
            default:
                yg2 yg2Var2 = (yg2) this.b;
                WorkRequest workRequest = (WorkRequest) this.c;
                xd1 xd1Var = yg2Var2.f;
                xd1Var.getClass();
                WorkDatabase workDatabase2 = yg2Var2.c;
                workDatabase2.getClass();
                Configuration configuration = yg2Var2.b;
                configuration.getClass();
                List list = yg2Var2.e;
                list.getClass();
                return sh2.a(xd1Var, workDatabase2, configuration, list, workRequest.getWorkSpec(), workRequest.getTags());
        }
    }

    public /* synthetic */ he(Object obj, Object obj2, byte b) {
        this.a = b;
        this.b = obj;
        this.c = obj2;
    }
}
