package defpackage;

import androidx.navigation.NavArgument;
import androidx.navigation.NavBackStackEntry;
import androidx.navigation.NavDestination;
import androidx.navigation.fragment.FragmentNavigator;
import androidx.room.DatabaseConfiguration;
import androidx.room.RoomDatabase;
import androidx.room.RoomSQLiteQuery;
import androidx.room.r;
import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.work.WorkQuery;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecDao;
import androidx.work.impl.utils.RawQueries;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.UUID;
import java.util.concurrent.Callable;
import kotlin.jvm.functions.Function0;
import kotlin.jvm.functions.Function1;
import kotlinx.serialization.descriptors.SerialDescriptor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class i implements Function1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ i(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        byte b = this.a;
        Object obj2 = this.b;
        switch (b) {
            case 0:
                return obj == ((j) obj2) ? "(this Collection)" : String.valueOf(obj);
            case 1:
                ((SQLiteConnection) obj).getClass();
                return ((Callable) obj2).call();
            case 2:
                NavBackStackEntry navBackStackEntry = (NavBackStackEntry) obj;
                navBackStackEntry.getClass();
                return new zp((FragmentNavigator) obj2, navBackStackEntry, (byte) 1);
            case 3:
                return ((zv0) obj2).e(((Integer) obj).intValue());
            case 4:
                NavDestination navDestination = (NavDestination) obj;
                navDestination.getClass();
                Map<String, NavArgument> arguments = navDestination.getArguments();
                LinkedHashMap linkedHashMap = new LinkedHashMap(wv0.B(arguments.size()));
                Iterator<T> it = arguments.entrySet().iterator();
                while (it.hasNext()) {
                    Map.Entry entry = (Map.Entry) it.next();
                    linkedHashMap.put(entry.getKey(), ((NavArgument) entry.getValue()).getType());
                }
                return dn1.b(obj2, linkedHashMap);
            case 5:
                mn mnVar = (mn) obj;
                mnVar.getClass();
                y40 y40Var = ((rb1) obj2).b;
                y40Var.getClass();
                mnVar.b = y40Var;
                return w82.INSTANCE;
            case 6:
                SerialDescriptor serialDescriptor = (SerialDescriptor) obj2;
                int iIntValue = ((Integer) obj).intValue();
                return serialDescriptor.getElementName(iIntValue) + ": " + serialDescriptor.getElementDescriptor(iIntValue).getSerialName();
            case 7:
                rb1 rb1Var = (rb1) obj2;
                mn mnVar2 = (mn) obj;
                mnVar2.getClass();
                ry1.INSTANCE.getClass();
                sy1.INSTANCE.getClass();
                mn.a(mnVar2, "type", sy1.a);
                String str = "kotlinx.serialization.Polymorphic<" + ((ln) rb1Var.d).getSimpleName() + '>';
                xs1 xs1Var = xs1.INSTANCE;
                SerialDescriptor[] serialDescriptorArr = new SerialDescriptor[0];
                xs1Var.getClass();
                if (ty1.x(str)) {
                    jj1.h("Blank serial names are prohibited");
                    return null;
                }
                if (xs1Var == cz1.INSTANCE) {
                    jj1.h("For StructureKind.CLASS please use 'buildClassSerialDescriptor' instead");
                    return null;
                }
                mn mnVar3 = new mn(str);
                mn.a(mnVar2, AppMeasurementSdk.ConditionalUserProperty.VALUE, new ws1(str, xs1Var, mnVar3.c.size(), nb.J(serialDescriptorArr), mnVar3));
                y40 y40Var2 = rb1Var.b;
                y40Var2.getClass();
                mnVar2.b = y40Var2;
                return w82.INSTANCE;
            case 8:
                SupportSQLiteDatabase supportSQLiteDatabase = (SupportSQLiteDatabase) obj;
                supportSQLiteDatabase.getClass();
                ((r) obj2).h = supportSQLiteDatabase;
                return w82.INSTANCE;
            case 9:
                DatabaseConfiguration databaseConfiguration = (DatabaseConfiguration) obj;
                RoomDatabase.Companion companion = RoomDatabase.Companion;
                databaseConfiguration.getClass();
                return ((RoomDatabase) obj2).createOpenHelper(databaseConfiguration);
            case 10:
                RoomDatabase.Companion companion2 = RoomDatabase.Companion;
                ((SQLiteConnection) obj).getClass();
                return ((Function0) obj2).invoke();
            case 11:
                SQLiteStatement sQLiteStatement = (SQLiteStatement) obj;
                sQLiteStatement.getClass();
                ((Function1) obj2).invoke(new pf(sQLiteStatement));
                return w82.INSTANCE;
            case 12:
                SQLiteStatement sQLiteStatement2 = (SQLiteStatement) obj;
                RoomSQLiteQuery.Companion companion3 = RoomSQLiteQuery.Companion;
                sQLiteStatement2.getClass();
                ((RoomSQLiteQuery) obj2).bindTo(sQLiteStatement2);
                return w82.INSTANCE;
            case 13:
                obj.getClass();
                return ((m3) obj2).invoke();
            case 14:
                WorkDatabase workDatabase = (WorkDatabase) obj;
                workDatabase.getClass();
                WorkSpecDao workSpecDaoH = workDatabase.h();
                String string = ((UUID) obj2).toString();
                string.getClass();
                WorkSpec.WorkInfoPojo workStatusPojoForId = workSpecDaoH.getWorkStatusPojoForId(string);
                if (workStatusPojoForId != null) {
                    return workStatusPojoForId.toWorkInfo();
                }
                return null;
            case 15:
                WorkDatabase workDatabase2 = (WorkDatabase) obj;
                workDatabase2.getClass();
                Object objApply = WorkSpec.WORK_INFO_MAPPER.apply(workDatabase2.d().getWorkInfoPojos(RawQueries.toRawQuery((WorkQuery) obj2)));
                objApply.getClass();
                return (List) objApply;
            default:
                WorkDatabase workDatabase3 = (WorkDatabase) obj;
                workDatabase3.getClass();
                Object objApply2 = WorkSpec.WORK_INFO_MAPPER.apply(workDatabase3.h().getWorkStatusPojoForIds((List) obj2));
                objApply2.getClass();
                return (List) objApply2;
        }
    }
}
