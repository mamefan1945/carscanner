package defpackage;

import android.content.Context;
import androidx.activity.OnBackPressedDispatcher;
import androidx.lifecycle.Lifecycle;
import androidx.lifecycle.ViewModelProvider;
import androidx.lifecycle.ViewModelStoreOwner;
import androidx.lifecycle.d0;
import androidx.lifecycle.viewmodel.CreationExtras;
import androidx.lifecycle.y;
import androidx.navigation.NavBackStackEntry;
import androidx.navigation.NavDeepLink;
import androidx.navigation.fragment.NavHostFragment;
import androidx.room.BaseRoomConnectionManager;
import androidx.room.RoomDatabase;
import androidx.room.SharedSQLiteStatement;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.utils.EnqueueRunnable;
import androidx.work.impl.utils.PreferenceUtils;
import java.io.File;
import java.util.concurrent.Callable;
import kotlin.jvm.functions.Function0;
import kotlinx.serialization.descriptors.SerialDescriptor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class ob implements Function0 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ ob(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() {
        qe0 qe0Var;
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 0:
                return new v((Object[]) obj, (byte) 1);
            case 1:
                yg2 yg2Var = (yg2) obj;
                WorkDatabase workDatabase = yg2Var.c;
                workDatabase.getClass();
                workDatabase.runInTransaction(new e8((Object) workDatabase, (Object) yg2Var, (byte) 2));
                return w82.INSTANCE;
            case 2:
                return ((BaseRoomConnectionManager.DriverWrapper) obj).open(":memory:");
            case 3:
                ((gt) obj).m = null;
                return w82.INSTANCE;
            case 4:
                re0 re0Var = (re0) obj;
                String str = re0Var.b;
                if (str == null || !re0Var.d) {
                    qe0Var = new qe0(re0Var.a, re0Var.b, new gv0((byte) 19), re0Var.c, re0Var.e);
                } else {
                    Context context = re0Var.a;
                    context.getClass();
                    File noBackupFilesDir = context.getNoBackupFilesDir();
                    noBackupFilesDir.getClass();
                    qe0Var = new qe0(re0Var.a, new File(noBackupFilesDir, str).getAbsolutePath(), new gv0((byte) 19), re0Var.c, re0Var.e);
                }
                qe0Var.setWriteAheadLoggingEnabled(re0Var.g);
                return qe0Var;
            case 5:
                v21 v21Var = ((NavBackStackEntry) obj).h;
                if (!v21Var.i) {
                    my1.k("You cannot access the NavBackStackEntry's SavedStateHandle until it is added to the NavController's back stack (i.e., the Lifecycle of the NavBackStackEntry reaches the CREATED state).");
                    return null;
                }
                if (v21Var.j.getCurrentState() == Lifecycle.State.DESTROYED) {
                    my1.k("You cannot access the NavBackStackEntry's SavedStateHandle after the NavBackStackEntry is destroyed.");
                    return null;
                }
                d0 d0Var = ViewModelProvider.Companion;
                NavBackStackEntry navBackStackEntry = v21Var.a;
                ViewModelProvider.Factory factory = (ViewModelProvider.Factory) v21Var.m.getValue();
                CreationExtras defaultViewModelCreationExtras = navBackStackEntry.getDefaultViewModelCreationExtras();
                d0Var.getClass();
                factory.getClass();
                defaultViewModelCreationExtras.getClass();
                return ((u21) new ViewModelProvider(navBackStackEntry.getViewModelStore(), factory, defaultViewModelCreationExtras).get(pj1.a(u21.class))).b;
            case 6:
                return new NavDeepLink((String) obj, null, null);
            case 7:
                return NavHostFragment.e((NavHostFragment) obj);
            case 8:
                ((Function0) obj).invoke();
                return w82.INSTANCE;
            case 9:
                return vo.c("kotlin.Unit", ez1.INSTANCE, new SerialDescriptor[0], new i((rb1) obj, (byte) 5));
            case 10:
                return new w81((OnBackPressedDispatcher) obj);
            case 11:
                pa1 pa1Var = (pa1) obj;
                return pa1Var.a.open(pa1Var.b);
            case 12:
                rb1 rb1Var = (rb1) obj;
                return new ps(vo.c("kotlinx.serialization.Polymorphic", qb1.INSTANCE, new SerialDescriptor[0], new i(rb1Var, (byte) 7)), (ln) rb1Var.d);
            case 13:
                ((WorkDatabase) obj).h().pruneFinishedWorkWithZeroDependentsIgnoringKeepForAtLeast();
                return w82.INSTANCE;
            case 14:
                RoomDatabase.Companion companion = RoomDatabase.Companion;
                ((Runnable) obj).run();
                return w82.INSTANCE;
            case 15:
                RoomDatabase.Companion companion2 = RoomDatabase.Companion;
                return ((Callable) obj).call();
            case 16:
                return y.c((ViewModelStoreOwner) obj);
            case 17:
                tq1 tq1Var = (tq1) obj;
                tq1Var.getLifecycle().addObserver(new gj1(tq1Var));
                return w82.INSTANCE;
            case 18:
                return obj;
            case 19:
                ws1 ws1Var = (ws1) obj;
                return Integer.valueOf(pw2.e(ws1Var, ws1Var.k));
            case 20:
                SharedSQLiteStatement sharedSQLiteStatement = (SharedSQLiteStatement) obj;
                return sharedSQLiteStatement.a.compileStatement(sharedSQLiteStatement.createQuery());
            case 21:
                EnqueueRunnable.a((mg2) obj);
                return w82.INSTANCE;
            default:
                return Long.valueOf(((PreferenceUtils) obj).getLastCancelAllTimeMillis());
        }
    }
}
