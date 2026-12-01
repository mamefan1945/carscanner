package defpackage;

import androidx.arch.core.util.Function;
import androidx.lifecycle.MediatorLiveData;
import androidx.navigation.NavController;
import androidx.navigation.NavDestination;
import androidx.navigation.NavGraph;
import androidx.room.util.SQLiteConnectionUtil;
import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.sqlite.db.SupportSQLiteStatement;
import androidx.work.Data;
import androidx.work.WorkInfo;
import androidx.work.impl.constraints.ConstraintsState;
import androidx.work.impl.model.Dependency;
import androidx.work.impl.model.DependencyDao_Impl;
import androidx.work.impl.model.Preference;
import androidx.work.impl.model.PreferenceDao_Impl;
import androidx.work.impl.model.SystemIdInfo;
import androidx.work.impl.model.SystemIdInfoDao_Impl;
import androidx.work.impl.model.WorkName;
import androidx.work.impl.model.WorkNameDao_Impl;
import androidx.work.impl.model.WorkProgress;
import androidx.work.impl.model.WorkProgressDao_Impl;
import androidx.work.impl.model.WorkSpecDao_Impl;
import androidx.work.impl.model.WorkTag;
import androidx.work.impl.model.WorkTagDao_Impl;
import androidx.work.impl.model.WorkTypeConverters;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class kc implements Function1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;
    public final /* synthetic */ Object c;

    public /* synthetic */ kc(Object obj, Object obj2, byte b) {
        this.a = b;
        this.b = obj;
        this.c = obj2;
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        byte b = this.a;
        Object obj2 = this.c;
        Object obj3 = this.b;
        switch (b) {
            case 0:
                mc mcVar = (mc) obj3;
                Function1 function1 = (Function1) obj2;
                SupportSQLiteDatabase supportSQLiteDatabase = (SupportSQLiteDatabase) obj;
                supportSQLiteDatabase.getClass();
                SupportSQLiteStatement supportSQLiteStatementK = supportSQLiteDatabase.k(mcVar.a);
                int length = mcVar.c.length;
                for (int i = 1; i < length; i++) {
                    int i2 = mcVar.c[i];
                    if (i2 == 1) {
                        supportSQLiteStatementK.bindLong(i, mcVar.d[i]);
                    } else if (i2 == 2) {
                        supportSQLiteStatementK.bindDouble(i, mcVar.e[i]);
                    } else if (i2 == 3) {
                        String str = mcVar.f[i];
                        str.getClass();
                        supportSQLiteStatementK.bindString(i, str);
                    } else if (i2 == 4) {
                        byte[] bArr = mcVar.g[i];
                        bArr.getClass();
                        supportSQLiteStatementK.bindBlob(i, bArr);
                    } else if (i2 == 5) {
                        supportSQLiteStatementK.bindNull(i);
                    }
                }
                return function1.invoke(supportSQLiteStatementK);
            case 1:
                SQLiteConnection sQLiteConnection = (SQLiteConnection) obj;
                DependencyDao_Impl.Companion companion = DependencyDao_Impl.Companion;
                sQLiteConnection.getClass();
                ((DependencyDao_Impl) obj3).b.insert(sQLiteConnection, (Dependency) obj2);
                return w82.INSTANCE;
            case 2:
                ((nh0) obj3).b.removeCallbacks((e8) obj2);
                return w82.INSTANCE;
            case 3:
                ((m21) obj3).c(((l21) obj2).owner);
                return w82.INSTANCE;
            case 4:
                NavDestination navDestination = (NavDestination) obj3;
                NavController navController = (NavController) obj2;
                e41 e41Var = (e41) obj;
                e41Var.getClass();
                d41 d41Var = e41Var.a;
                d41Var.f = 0;
                d41Var.g = 0;
                d41Var.h = -1;
                d41Var.i = -1;
                if (navDestination instanceof NavGraph) {
                    NavDestination.Companion.getClass();
                    for (NavDestination navDestination2 : u31.b(navDestination)) {
                        NavDestination currentDestination = navController.getCurrentDestination();
                        if (im0.c(navDestination2, currentDestination != null ? currentDestination.getParent() : null)) {
                        }
                    }
                    if (NavController.j) {
                        x31 x31Var = NavGraph.Companion;
                        NavGraph graph = navController.getGraph();
                        x31Var.getClass();
                        e41Var.b = x31.a(graph).getId();
                        e41Var.c = true;
                    }
                }
                return w82.INSTANCE;
            case 5:
                int i3 = dn0.a;
                ((rx1) obj3).c(null);
                ((ae1) obj2).j((ConstraintsState) obj);
                return w82.INSTANCE;
            case 6:
                SQLiteConnection sQLiteConnection2 = (SQLiteConnection) obj;
                PreferenceDao_Impl.Companion companion2 = PreferenceDao_Impl.Companion;
                sQLiteConnection2.getClass();
                ((PreferenceDao_Impl) obj3).b.insert(sQLiteConnection2, (Preference) obj2);
                return w82.INSTANCE;
            case 7:
                SQLiteConnection sQLiteConnection3 = (SQLiteConnection) obj;
                SystemIdInfoDao_Impl.Companion companion3 = SystemIdInfoDao_Impl.Companion;
                sQLiteConnection3.getClass();
                ((SystemIdInfoDao_Impl) obj3).b.insert(sQLiteConnection3, (SystemIdInfo) obj2);
                return w82.INSTANCE;
            case 8:
                ((MediatorLiveData) obj3).setValue(((Function1) obj2).invoke(obj));
                return w82.INSTANCE;
            case 9:
                MediatorLiveData mediatorLiveData = (MediatorLiveData) obj3;
                mj1 mj1Var = (mj1) obj2;
                T value = mediatorLiveData.getValue();
                if (mj1Var.element || ((value == 0 && obj != null) || (value != 0 && !value.equals(obj)))) {
                    mj1Var.element = false;
                    mediatorLiveData.setValue(obj);
                }
                return w82.INSTANCE;
            case 10:
                ((MediatorLiveData) obj3).setValue(((Function) obj2).apply(obj));
                return w82.INSTANCE;
            case 11:
                SQLiteConnection sQLiteConnection4 = (SQLiteConnection) obj;
                WorkNameDao_Impl.Companion companion4 = WorkNameDao_Impl.Companion;
                sQLiteConnection4.getClass();
                ((WorkNameDao_Impl) obj3).b.insert(sQLiteConnection4, (WorkName) obj2);
                return w82.INSTANCE;
            case 12:
                SQLiteConnection sQLiteConnection5 = (SQLiteConnection) obj;
                WorkProgressDao_Impl.Companion companion5 = WorkProgressDao_Impl.Companion;
                sQLiteConnection5.getClass();
                ((WorkProgressDao_Impl) obj3).b.insert(sQLiteConnection5, (WorkProgress) obj2);
                return w82.INSTANCE;
            case 13:
                Data data = (Data) obj3;
                String str2 = (String) obj2;
                SQLiteConnection sQLiteConnection6 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion6 = WorkSpecDao_Impl.Companion;
                sQLiteConnection6.getClass();
                SQLiteStatement sQLiteStatementPrepare = sQLiteConnection6.prepare("UPDATE workspec SET output=? WHERE id=?");
                try {
                    sQLiteStatementPrepare.mo6bindBlob(1, Data.Companion.toByteArrayInternalV1(data));
                    sQLiteStatementPrepare.mo10bindText(2, str2);
                    sQLiteStatementPrepare.step();
                    return w82.INSTANCE;
                } finally {
                    sQLiteStatementPrepare.close();
                }
            case 14:
                WorkInfo.State state = (WorkInfo.State) obj3;
                String str3 = (String) obj2;
                SQLiteConnection sQLiteConnection7 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion7 = WorkSpecDao_Impl.Companion;
                sQLiteConnection7.getClass();
                SQLiteStatement sQLiteStatementPrepare2 = sQLiteConnection7.prepare("UPDATE workspec SET state=? WHERE id=?");
                try {
                    sQLiteStatementPrepare2.mo8bindLong(1, WorkTypeConverters.stateToInt(state));
                    sQLiteStatementPrepare2.mo10bindText(2, str3);
                    sQLiteStatementPrepare2.step();
                    return Integer.valueOf(SQLiteConnectionUtil.getTotalChangedRows(sQLiteConnection7));
                } finally {
                    sQLiteStatementPrepare2.close();
                }
            default:
                SQLiteConnection sQLiteConnection8 = (SQLiteConnection) obj;
                WorkTagDao_Impl.Companion companion8 = WorkTagDao_Impl.Companion;
                sQLiteConnection8.getClass();
                ((WorkTagDao_Impl) obj3).b.insert(sQLiteConnection8, (WorkTag) obj2);
                return w82.INSTANCE;
        }
    }
}
