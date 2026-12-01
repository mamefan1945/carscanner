package defpackage;

import android.content.ContentProviderClient;
import android.content.res.TypedArray;
import android.drm.DrmManagerClient;
import android.media.MediaDrm;
import android.media.MediaMetadataRetriever;
import android.widget.EditText;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.fragment.app.Fragment;
import androidx.lifecycle.ViewModel;
import androidx.lifecycle.ViewModelProvider;
import androidx.lifecycle.viewmodel.CreationExtras;
import androidx.recyclerview.widget.RecyclerView;
import androidx.room.migration.AutoMigrationSpec;
import androidx.sqlite.SQLite;
import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import androidx.sqlite.driver.SupportSQLiteConnection;
import androidx.work.impl.model.WorkTag;
import androidx.work.impl.model.WorkTagDao;
import com.android.billingclient.api.BillingResult;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.util.Iterator;
import java.util.Set;
import java.util.concurrent.ExecutorService;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.h;
import kotlin.reflect.KClass;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract /* synthetic */ class b2 {
    public static /* synthetic */ boolean A(Object obj) {
        return obj != null;
    }

    public static boolean B(Method method) {
        method.getClass();
        return Modifier.isPublic(method.getModifiers());
    }

    public static boolean C(Method method, yj1 yj1Var) {
        method.getClass();
        yj1Var.getClass();
        return Modifier.isPublic(method.getModifiers());
    }

    public static void D(EditText... editTextArr) {
        if (editTextArr.length == 0) {
            return;
        }
        byte b = 1;
        qn qnVar = new qn(editTextArr, b);
        for (EditText editText : editTextArr) {
            editText.setOnFocusChangeListener(qnVar);
        }
        EditText editText2 = editTextArr[0];
        editText2.postDelayed(new eg(editText2, b), 100L);
    }

    public static ViewModel a(ViewModelProvider.Factory factory, KClass kClass, CreationExtras creationExtras) {
        kClass.getClass();
        creationExtras.getClass();
        return factory.create(d72.j(kClass), creationExtras);
    }

    public static void b(WorkTagDao workTagDao, String str, Set set) {
        str.getClass();
        set.getClass();
        Iterator it = set.iterator();
        while (it.hasNext()) {
            workTagDao.insert(new WorkTag((String) it.next(), str));
        }
    }

    public static void c(AutoMigrationSpec autoMigrationSpec, SQLiteConnection sQLiteConnection) {
        if (sQLiteConnection instanceof SupportSQLiteConnection) {
            autoMigrationSpec.h(((SupportSQLiteConnection) sQLiteConnection).getDb());
        }
    }

    public static /* synthetic */ Flow d(pf0 pf0Var, CoroutineContext coroutineContext, int i, ch chVar, int i2) {
        if ((i2 & 1) != 0) {
            coroutineContext = h.INSTANCE;
        }
        if ((i2 & 2) != 0) {
            i = -3;
        }
        if ((i2 & 4) != 0) {
            chVar = ch.SUSPEND;
        }
        return pf0Var.a(coroutineContext, i, chVar);
    }

    public static int e(String str) {
        str.getClass();
        switch (str) {
            case "easing":
                return TypedValues.AttributesType.TYPE_EASING;
            case "rotationX":
                return 308;
            case "rotationY":
                return 309;
            case "rotationZ":
                return 310;
            case "translationX":
                return 304;
            case "translationY":
                return 305;
            case "translationZ":
                return 306;
            case "progress":
                return 315;
            case "pivotX":
                return 313;
            case "pivotY":
                return 314;
            case "scaleX":
                return 311;
            case "scaleY":
                return 312;
            case "target":
                return 101;
            case "elevation":
                return 307;
            case "alpha":
                return 303;
            case "frame":
                return 100;
            case "curveFit":
                return 301;
            case "pathRotate":
                return TypedValues.AttributesType.TYPE_PATH_ROTATE;
            case "pivotTarget":
                return TypedValues.AttributesType.TYPE_PIVOT_TARGET;
            case "visibility":
                return 302;
            default:
                return -1;
        }
    }

    public static int f(String str) {
        str.getClass();
        switch (str) {
            case "easing":
                return TypedValues.CycleType.TYPE_EASING;
            case "rotationX":
                return 308;
            case "rotationY":
                return 309;
            case "rotationZ":
                return 310;
            case "translationX":
                return 304;
            case "translationY":
                return 305;
            case "translationZ":
                return 306;
            case "progress":
                return 315;
            case "pivotX":
                return 313;
            case "pivotY":
                return 314;
            case "scaleX":
                return 311;
            case "scaleY":
                return 312;
            case "alpha":
                return TypedValues.CycleType.TYPE_ALPHA;
            case "curveFit":
                return TypedValues.CycleType.TYPE_CURVE_FIT;
            case "pathRotate":
                return TypedValues.CycleType.TYPE_PATH_ROTATE;
            case "visibility":
                return TypedValues.CycleType.TYPE_VISIBILITY;
            default:
                return -1;
        }
    }

    public static float g(float f, float f2, float f3, float f4) {
        return ((f - f2) * f3) + f4;
    }

    public static tp h(int i, String str) {
        SQLite.throwSQLiteException(i, str);
        return new tp();
    }

    public static BillingResult i(int i, String str) {
        BillingResult.Builder builderNewBuilder = BillingResult.newBuilder();
        builderNewBuilder.setResponseCode(i);
        builderNewBuilder.setDebugMessage(str);
        return builderNewBuilder.build();
    }

    public static String j(int i, String str) {
        return str + i;
    }

    public static String k(int i, String str, String str2) {
        return str + i + str2;
    }

    public static String l(int i, String str, String str2, int i2) {
        return str + i + str2 + i2;
    }

    public static String m(RecyclerView recyclerView, StringBuilder sb) {
        sb.append(recyclerView.exceptionLabel());
        return sb.toString();
    }

    public static String n(ProtoParametersSerialization protoParametersSerialization, StringBuilder sb) {
        sb.append(protoParametersSerialization.getKeyTemplate().getTypeUrl());
        return sb.toString();
    }

    public static String o(String str, Fragment fragment, String str2) {
        return str + fragment + str2;
    }

    public static String p(String str, String str2) {
        return str + str2;
    }

    public static String q(String str, String str2, String str3) {
        return str + str2 + str3;
    }

    public static String r(StringBuilder sb, String str, int i) {
        sb.append(i);
        sb.append(str);
        return sb.toString();
    }

    public static String s(StringBuilder sb, String str, String str2) {
        sb.append(str);
        sb.append(str2);
        return sb.toString();
    }

    public static StringBuilder t(int i, String str, String str2) {
        StringBuilder sb = new StringBuilder(str);
        sb.append(i);
        sb.append(str2);
        return sb;
    }

    public static StringBuilder u(String str, String str2) {
        StringBuilder sb = new StringBuilder(str);
        sb.append(str2);
        return sb;
    }

    public static StringBuilder v(String str, String str2, String str3) {
        StringBuilder sb = new StringBuilder(str);
        sb.append(str2);
        sb.append(str3);
        return sb;
    }

    /* JADX WARN: Multi-variable type inference failed */
    public static /* synthetic */ void w(SQLiteStatement sQLiteStatement) throws Exception {
        if (sQLiteStatement instanceof AutoCloseable) {
            sQLiteStatement.close();
            return;
        }
        if (sQLiteStatement instanceof ExecutorService) {
            mp0.z((ExecutorService) sQLiteStatement);
            return;
        }
        if (sQLiteStatement instanceof TypedArray) {
            ((TypedArray) sQLiteStatement).recycle();
            return;
        }
        if (sQLiteStatement instanceof MediaMetadataRetriever) {
            ((MediaMetadataRetriever) sQLiteStatement).release();
            return;
        }
        if (sQLiteStatement instanceof MediaDrm) {
            ((MediaDrm) sQLiteStatement).release();
            return;
        }
        if (sQLiteStatement instanceof DrmManagerClient) {
            ((DrmManagerClient) sQLiteStatement).release();
        } else if (sQLiteStatement instanceof ContentProviderClient) {
            ((ContentProviderClient) sQLiteStatement).release();
        } else {
            p5.g();
        }
    }

    public static /* synthetic */ void x(AutoCloseable autoCloseable) throws Exception {
        if (autoCloseable instanceof AutoCloseable) {
            autoCloseable.close();
            return;
        }
        if (autoCloseable instanceof ExecutorService) {
            mp0.z((ExecutorService) autoCloseable);
            return;
        }
        if (autoCloseable instanceof TypedArray) {
            ((TypedArray) autoCloseable).recycle();
            return;
        }
        if (autoCloseable instanceof MediaMetadataRetriever) {
            ((MediaMetadataRetriever) autoCloseable).release();
            return;
        }
        if (autoCloseable instanceof MediaDrm) {
            ((MediaDrm) autoCloseable).release();
            return;
        }
        if (autoCloseable instanceof DrmManagerClient) {
            ((DrmManagerClient) autoCloseable).release();
        } else if (autoCloseable instanceof ContentProviderClient) {
            ((ContentProviderClient) autoCloseable).release();
        } else {
            p5.g();
        }
    }

    public static boolean y(ProtoParametersSerialization protoParametersSerialization, String str) {
        return protoParametersSerialization.getKeyTemplate().getTypeUrl().equals(str);
    }

    public static boolean z(Class cls, Method method, Class cls2) {
        cls.getClass();
        return method.getReturnType().equals(cls2);
    }
}
