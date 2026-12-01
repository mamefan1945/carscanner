package defpackage;

import android.content.Context;
import android.os.Build;
import android.os.Bundle;
import android.os.IBinder;
import android.os.Parcel;
import android.os.Parcelable;
import android.util.Size;
import android.util.SizeF;
import android.view.Display;
import android.view.ViewGroup;
import androidx.core.view.RoundedCornerCompat;
import androidx.room.Room;
import androidx.work.Clock;
import androidx.work.Configuration;
import androidx.work.Logger;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.background.greedy.GreedyScheduler;
import androidx.work.impl.background.systemjob.SystemJobScheduler;
import androidx.work.impl.background.systemjob.SystemJobService;
import androidx.work.impl.constraints.trackers.Trackers;
import androidx.work.impl.utils.PackageManagerHelper;
import androidx.work.impl.utils.taskexecutor.SerialExecutor;
import androidx.work.impl.utils.taskexecutor.WorkManagerTaskExecutor;
import com.google.common.collect.h;
import java.io.Serializable;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;
import java.util.ArrayList;
import java.util.Collection;
import java.util.Comparator;
import java.util.SortedSet;
import kotlin.coroutines.CoroutineContext;
import kotlin.jvm.functions.Function1;
import kotlinx.coroutines.flow.Flow;
import kotlinx.coroutines.flow.StateFlow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ah2 {
    public static final v2 a = new v2(7);
    public static final ip b = new ip(5);
    public static final wx2 c = new wx2(3);
    public static boolean d = true;
    public static Method e;
    public static boolean f;

    public static void A(ViewGroup viewGroup, boolean z) {
        if (Build.VERSION.SDK_INT >= 29) {
            ua.E(viewGroup, z);
        } else if (d) {
            try {
                ua.E(viewGroup, z);
            } catch (NoSuchMethodError unused) {
                d = false;
            }
        }
    }

    public static void B(String str) {
        if (str.equals("iss") || str.equals("sub") || str.equals("aud") || str.equals("exp") || str.equals("nbf") || str.equals("iat") || str.equals("jti")) {
            jj1.h(b2.q("claim '", str, "' is invalid because it's a registered name; use the corresponding setter method."));
        }
    }

    public static int C(Parcel parcel) {
        int i = parcel.readInt();
        int iY = y(parcel, i);
        char c2 = (char) i;
        int iDataPosition = parcel.dataPosition();
        if (c2 != 20293) {
            throw new tp("Expected object header. Got 0x".concat(String.valueOf(Integer.toHexString(i))), parcel);
        }
        int i2 = iY + iDataPosition;
        if (i2 >= iDataPosition && i2 <= parcel.dataSize()) {
            return i2;
        }
        StringBuilder sb = new StringBuilder(String.valueOf(iDataPosition).length() + 32 + String.valueOf(i2).length());
        sb.append("Size read is invalid start=");
        sb.append(iDataPosition);
        sb.append(" end=");
        sb.append(i2);
        throw new tp(sb.toString(), parcel);
    }

    public static int D(int i) {
        return (int) (((long) Integer.rotateLeft((int) (((long) i) * (-862048943)), 15)) * 461845907);
    }

    public static void E(Parcel parcel, int i, int i2) {
        int iY = y(parcel, i);
        if (iY == i2) {
            return;
        }
        String hexString = Integer.toHexString(iY);
        int length = String.valueOf(i2).length();
        StringBuilder sb = new StringBuilder(String.valueOf(hexString).length() + length + 19 + String.valueOf(iY).length() + 4 + 1);
        sb.append("Expected size ");
        sb.append(i2);
        sb.append(" got ");
        sb.append(iY);
        sb.append(" (0x");
        sb.append(hexString);
        sb.append(")");
        throw new tp(sb.toString(), parcel);
    }

    public static void F(Parcel parcel, int i) {
        if (i == 4) {
            return;
        }
        String hexString = Integer.toHexString(i);
        int length = String.valueOf(4).length();
        int length2 = String.valueOf(i).length();
        StringBuilder sb = new StringBuilder(String.valueOf(hexString).length() + length + 19 + length2 + 4 + 1);
        sb.append("Expected size 4 got ");
        sb.append(i);
        sb.append(" (0x");
        sb.append(hexString);
        sb.append(")");
        throw new tp(sb.toString(), parcel);
    }

    public static void G(int i, int i2) {
        String strW;
        if (i < 0 || i >= i2) {
            if (i < 0) {
                strW = aj2.w("%s (%s) must not be negative", "index", Integer.valueOf(i));
            } else {
                if (i2 < 0) {
                    ui2.c(String.valueOf(i2).length() + 15, i2, "negative size: ");
                    return;
                }
                strW = aj2.w("%s (%s) must be less than size (%s)", "index", Integer.valueOf(i), Integer.valueOf(i2));
            }
            throw new IndexOutOfBoundsException(strW);
        }
    }

    public static void H(int i, int i2, int i3) {
        String strI;
        if (i < 0 || i2 < i || i2 > i3) {
            if (i < 0 || i > i3) {
                strI = I(i, i3, "start index");
            } else {
                strI = (i2 < 0 || i2 > i3) ? I(i2, i3, "end index") : aj2.w("end index (%s) must not be less than start index (%s)", Integer.valueOf(i2), Integer.valueOf(i));
            }
            throw new IndexOutOfBoundsException(strI);
        }
    }

    public static String I(int i, int i2, String str) {
        if (i < 0) {
            return aj2.w("%s (%s) must not be negative", str, Integer.valueOf(i));
        }
        if (i2 >= 0) {
            return aj2.w("%s (%s) must not be greater than size (%s)", str, Integer.valueOf(i), Integer.valueOf(i2));
        }
        ui2.c(String.valueOf(i2).length() + 15, i2, "negative size: ");
        return null;
    }

    public static final Bundle a(z91... z91VarArr) {
        Bundle bundle = new Bundle(z91VarArr.length);
        for (z91 z91Var : z91VarArr) {
            String str = (String) z91Var.a;
            Object obj = z91Var.b;
            if (obj == null) {
                bundle.putString(str, null);
            } else if (obj instanceof Boolean) {
                bundle.putBoolean(str, ((Boolean) obj).booleanValue());
            } else if (obj instanceof Byte) {
                bundle.putByte(str, ((Number) obj).byteValue());
            } else if (obj instanceof Character) {
                bundle.putChar(str, ((Character) obj).charValue());
            } else if (obj instanceof Double) {
                bundle.putDouble(str, ((Number) obj).doubleValue());
            } else if (obj instanceof Float) {
                bundle.putFloat(str, ((Number) obj).floatValue());
            } else if (obj instanceof Integer) {
                bundle.putInt(str, ((Number) obj).intValue());
            } else if (obj instanceof Long) {
                bundle.putLong(str, ((Number) obj).longValue());
            } else if (obj instanceof Short) {
                bundle.putShort(str, ((Number) obj).shortValue());
            } else if (obj instanceof Bundle) {
                bundle.putBundle(str, (Bundle) obj);
            } else if (obj instanceof CharSequence) {
                bundle.putCharSequence(str, (CharSequence) obj);
            } else if (obj instanceof Parcelable) {
                bundle.putParcelable(str, (Parcelable) obj);
            } else if (obj instanceof boolean[]) {
                bundle.putBooleanArray(str, (boolean[]) obj);
            } else if (obj instanceof byte[]) {
                bundle.putByteArray(str, (byte[]) obj);
            } else if (obj instanceof char[]) {
                bundle.putCharArray(str, (char[]) obj);
            } else if (obj instanceof double[]) {
                bundle.putDoubleArray(str, (double[]) obj);
            } else if (obj instanceof float[]) {
                bundle.putFloatArray(str, (float[]) obj);
            } else if (obj instanceof int[]) {
                bundle.putIntArray(str, (int[]) obj);
            } else if (obj instanceof long[]) {
                bundle.putLongArray(str, (long[]) obj);
            } else if (obj instanceof short[]) {
                bundle.putShortArray(str, (short[]) obj);
            } else if (obj instanceof Object[]) {
                Class<?> componentType = obj.getClass().getComponentType();
                componentType.getClass();
                if (Parcelable.class.isAssignableFrom(componentType)) {
                    bundle.putParcelableArray(str, (Parcelable[]) obj);
                } else if (String.class.isAssignableFrom(componentType)) {
                    bundle.putStringArray(str, (String[]) obj);
                } else if (CharSequence.class.isAssignableFrom(componentType)) {
                    bundle.putCharSequenceArray(str, (CharSequence[]) obj);
                } else {
                    if (!Serializable.class.isAssignableFrom(componentType)) {
                        p5.l("Illegal value array type ", componentType.getCanonicalName(), " for key \"", str, "\"");
                        return null;
                    }
                    bundle.putSerializable(str, (Serializable) obj);
                }
            } else if (obj instanceof Serializable) {
                bundle.putSerializable(str, (Serializable) obj);
            } else if (obj instanceof IBinder) {
                bundle.putBinder(str, (IBinder) obj);
            } else if (obj instanceof Size) {
                bundle.putSize(str, (Size) obj);
            } else {
                if (!(obj instanceof SizeF)) {
                    p5.l("Illegal value type ", obj.getClass().getCanonicalName(), " for key \"", str, "\"");
                    return null;
                }
                bundle.putSizeF(str, (SizeF) obj);
            }
        }
        return bundle;
    }

    public static final void b(Function1 function1, Object obj, CoroutineContext coroutineContext) throws IllegalAccessException, InvocationTargetException {
        tp tpVarC = c(function1, obj, null);
        if (tpVarC != null) {
            et.a(tpVarC, coroutineContext);
        }
    }

    public static final tp c(Function1 function1, Object obj, tp tpVar) throws IllegalAccessException, InvocationTargetException {
        try {
            function1.invoke(obj);
            return tpVar;
        } catch (Throwable th) {
            if (tpVar != null && tpVar.getCause() != th) {
                e03.a(tpVar, th);
                return tpVar;
            }
            return new tp("Exception in undelivered element handler for " + obj, th);
        }
    }

    public static void d(boolean z) {
        if (z) {
            return;
        }
        p5.g();
    }

    public static Bundle e(Parcel parcel, int i) {
        int iY = y(parcel, i);
        int iDataPosition = parcel.dataPosition();
        if (iY == 0) {
            return null;
        }
        Bundle bundle = parcel.readBundle();
        parcel.setDataPosition(iDataPosition + iY);
        return bundle;
    }

    public static Parcelable f(Parcel parcel, int i, Parcelable.Creator creator) {
        int iY = y(parcel, i);
        int iDataPosition = parcel.dataPosition();
        if (iY == 0) {
            return null;
        }
        Parcelable parcelable = (Parcelable) creator.createFromParcel(parcel);
        parcel.setDataPosition(iDataPosition + iY);
        return parcelable;
    }

    public static String g(Parcel parcel, int i) {
        int iY = y(parcel, i);
        int iDataPosition = parcel.dataPosition();
        if (iY == 0) {
            return null;
        }
        String string = parcel.readString();
        parcel.setDataPosition(iDataPosition + iY);
        return string;
    }

    public static ArrayList h(Parcel parcel, int i) {
        int iY = y(parcel, i);
        int iDataPosition = parcel.dataPosition();
        if (iY == 0) {
            return null;
        }
        ArrayList<String> arrayListCreateStringArrayList = parcel.createStringArrayList();
        parcel.setDataPosition(iDataPosition + iY);
        return arrayListCreateStringArrayList;
    }

    public static Object[] i(Parcel parcel, int i, Parcelable.Creator creator) {
        int iY = y(parcel, i);
        int iDataPosition = parcel.dataPosition();
        if (iY == 0) {
            return null;
        }
        Object[] objArrCreateTypedArray = parcel.createTypedArray(creator);
        parcel.setDataPosition(iDataPosition + iY);
        return objArrCreateTypedArray;
    }

    public static ArrayList j(Parcel parcel, int i, Parcelable.Creator creator) {
        int iY = y(parcel, i);
        int iDataPosition = parcel.dataPosition();
        if (iY == 0) {
            return null;
        }
        ArrayList arrayListCreateTypedArrayList = parcel.createTypedArrayList(creator);
        parcel.setDataPosition(iDataPosition + iY);
        return arrayListCreateTypedArrayList;
    }

    public static final yg2 k(Context context, Configuration configuration) {
        context.getClass();
        configuration.getClass();
        WorkManagerTaskExecutor workManagerTaskExecutor = new WorkManagerTaskExecutor(configuration.getTaskExecutor());
        ng2 ng2Var = WorkDatabase.Companion;
        Context applicationContext = context.getApplicationContext();
        applicationContext.getClass();
        SerialExecutor serialTaskExecutor = workManagerTaskExecutor.getSerialTaskExecutor();
        serialTaskExecutor.getClass();
        Clock clock = configuration.getClock();
        boolean z = context.getResources().getBoolean(pf1.workmanager_test_configuration);
        ng2Var.getClass();
        clock.getClass();
        WorkDatabase workDatabase = (WorkDatabase) (z ? Room.inMemoryDatabaseBuilder(applicationContext, WorkDatabase.class).allowMainThreadQueries() : Room.databaseBuilder(applicationContext, WorkDatabase.class, qg2.WORK_DATABASE_NAME).openHelperFactory(new o2(applicationContext, (byte) 19))).setQueryExecutor(serialTaskExecutor).addCallback(new nn(clock)).addMigrations(w01.INSTANCE).addMigrations(new yk1(applicationContext, 2, 3)).addMigrations(x01.INSTANCE).addMigrations(y01.INSTANCE).addMigrations(new yk1(applicationContext, 5, 6)).addMigrations(z01.INSTANCE).addMigrations(a11.INSTANCE).addMigrations(b11.INSTANCE).addMigrations(new yk1(applicationContext)).addMigrations(new yk1(applicationContext, 10, 11)).addMigrations(s01.INSTANCE).addMigrations(t01.INSTANCE).addMigrations(u01.INSTANCE).addMigrations(v01.INSTANCE).addMigrations(new yk1(applicationContext, 21, 22)).fallbackToDestructiveMigration(true).build();
        Context applicationContext2 = context.getApplicationContext();
        applicationContext2.getClass();
        Trackers trackers = new Trackers(applicationContext2, workManagerTaskExecutor, null, null, null, null, 60, null);
        xd1 xd1Var = new xd1(context.getApplicationContext(), configuration, workManagerTaskExecutor, workDatabase);
        zg2 zg2Var = zg2.INSTANCE;
        workDatabase.getClass();
        zg2Var.getClass();
        String str = ar1.a;
        SystemJobScheduler systemJobScheduler = new SystemJobScheduler(context, workDatabase, configuration);
        PackageManagerHelper.setComponentEnabled(context, SystemJobService.class, true);
        Logger.get().debug(ar1.a, "Created SystemJobScheduler and enabled SystemJobService");
        return new yg2(context.getApplicationContext(), configuration, workManagerTaskExecutor, workDatabase, vo.i(systemJobScheduler, new GreedyScheduler(context, configuration, trackers, xd1Var, new wg2(xd1Var, workManagerTaskExecutor), workManagerTaskExecutor)), xd1Var, trackers);
    }

    public static final Flow l(Flow flow) {
        if (flow instanceof StateFlow) {
            return flow;
        }
        if (flow instanceof f00) {
            f00 f00Var = (f00) flow;
            if (f00Var.keySelector == a && f00Var.areEquivalent == b) {
                return flow;
            }
        }
        return new f00(flow);
    }

    public static void m(Parcel parcel, int i) {
        if (parcel.dataPosition() == i) {
            return;
        }
        StringBuilder sb = new StringBuilder(String.valueOf(i).length() + 26);
        sb.append("Overread allowed size end=");
        sb.append(i);
        throw new tp(sb.toString(), parcel);
    }

    public static RoundedCornerCompat n(Display display, int i) {
        if (Build.VERSION.SDK_INT >= 31) {
            return RoundedCornerCompat.b(display.getRoundedCorner(i));
        }
        return null;
    }

    public static boolean o(Comparator comparator, Collection collection) {
        Object objComparator;
        comparator.getClass();
        collection.getClass();
        if (collection instanceof SortedSet) {
            objComparator = ((SortedSet) collection).comparator();
            if (objComparator == null) {
                objComparator = s21.b;
            }
        } else {
            if (!(collection instanceof h)) {
                return false;
            }
            objComparator = ((h) collection).c;
        }
        return comparator.equals(objComparator);
    }

    public static boolean p(Parcel parcel, int i) {
        E(parcel, i, 4);
        return parcel.readInt() != 0;
    }

    public static byte q(Parcel parcel, int i) {
        E(parcel, i, 4);
        return (byte) parcel.readInt();
    }

    public static double r(Parcel parcel, int i) {
        E(parcel, i, 8);
        return parcel.readDouble();
    }

    public static float s(Parcel parcel, int i) {
        E(parcel, i, 4);
        return parcel.readFloat();
    }

    public static Float t(Parcel parcel, int i) {
        int iY = y(parcel, i);
        if (iY == 0) {
            return null;
        }
        F(parcel, iY);
        return Float.valueOf(parcel.readFloat());
    }

    public static IBinder u(Parcel parcel, int i) {
        int iY = y(parcel, i);
        int iDataPosition = parcel.dataPosition();
        if (iY == 0) {
            return null;
        }
        IBinder strongBinder = parcel.readStrongBinder();
        parcel.setDataPosition(iDataPosition + iY);
        return strongBinder;
    }

    public static int v(Parcel parcel, int i) {
        E(parcel, i, 4);
        return parcel.readInt();
    }

    public static Integer w(Parcel parcel, int i) {
        int iY = y(parcel, i);
        if (iY == 0) {
            return null;
        }
        F(parcel, iY);
        return Integer.valueOf(parcel.readInt());
    }

    public static long x(Parcel parcel, int i) {
        E(parcel, i, 8);
        return parcel.readLong();
    }

    public static int y(Parcel parcel, int i) {
        return (i & oz1.CATEGORY_MASK) != -65536 ? (char) (i >> 16) : parcel.readInt();
    }

    public static void z(Parcel parcel, int i) {
        parcel.setDataPosition(parcel.dataPosition() + y(parcel, i));
    }
}
