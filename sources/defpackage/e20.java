package defpackage;

import android.content.ContentProviderClient;
import android.content.Context;
import android.content.pm.ApplicationInfo;
import android.content.pm.ProviderInfo;
import android.database.Cursor;
import android.database.MatrixCursor;
import android.net.Uri;
import android.os.Build;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import android.os.SystemClock;
import android.util.Log;
import com.google.android.gms.common.GoogleApiAvailabilityLight;
import com.google.android.gms.dynamic.IObjectWrapper;
import com.google.android.gms.dynamite.DynamiteModule$DynamiteLoaderClassLoader;
import java.lang.reflect.Field;
import java.lang.reflect.InvocationTargetException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e20 {
    public static final int LOCAL = -1;
    public static final int NONE = 0;
    public static final int NO_SELECTION = 0;
    public static final int REMOTE = 1;
    public static Boolean b = null;
    public static String c = null;
    public static boolean d = false;
    public static int e = -1;
    public static Boolean f;
    public static yi3 j;
    public static nj3 k;
    public final Context a;
    public static final ThreadLocal g = new ThreadLocal();
    public static final t4 h = new t4((byte) 10);
    public static final gy2 i = new gy2((byte) 9);
    public static final d20 PREFER_REMOTE = new wx2((byte) 12);
    public static final d20 PREFER_LOCAL = new gy2((byte) 13);
    public static final d20 PREFER_REMOTE_VERSION_NO_FORCE_STAGING = new gy2((byte) 14);
    public static final d20 PREFER_HIGHEST_OR_LOCAL_VERSION = new wx2((byte) 15);
    public static final d20 PREFER_HIGHEST_OR_LOCAL_VERSION_NO_FORCE_STAGING = new wx2((byte) 16);
    public static final d20 PREFER_HIGHEST_OR_REMOTE_VERSION = new gy2((byte) 16);
    public static final d20 zza = new wx2((byte) 17);
    public static final d20 zzb = new gy2((byte) 4);

    public e20(Context context) {
        this.a = context;
    }

    public static int a(Context context, String str) {
        try {
            ClassLoader classLoader = context.getApplicationContext().getClassLoader();
            StringBuilder sb = new StringBuilder(str.length() + 61);
            sb.append("com.google.android.gms.dynamite.descriptors.");
            sb.append(str);
            sb.append(".ModuleDescriptor");
            Class<?> clsLoadClass = classLoader.loadClass(sb.toString());
            Field declaredField = clsLoadClass.getDeclaredField("MODULE_ID");
            Field declaredField2 = clsLoadClass.getDeclaredField("MODULE_VERSION");
            if (d72.i(declaredField.get(null), str)) {
                return declaredField2.getInt(null);
            }
            String strValueOf = String.valueOf(declaredField.get(null));
            StringBuilder sb2 = new StringBuilder(strValueOf.length() + 50 + str.length() + 1);
            sb2.append("Module descriptor id '");
            sb2.append(strValueOf);
            sb2.append("' didn't match expected id '");
            sb2.append(str);
            sb2.append("'");
            Log.e("DynamiteModule", sb2.toString());
            return 0;
        } catch (ClassNotFoundException unused) {
            StringBuilder sb3 = new StringBuilder(str.length() + 45);
            sb3.append("Local module descriptor class for ");
            sb3.append(str);
            sb3.append(" not found.");
            Log.w("DynamiteModule", sb3.toString());
            return 0;
        } catch (Exception e2) {
            Log.e("DynamiteModule", "Failed to load module descriptor class: ".concat(String.valueOf(e2.getMessage())));
            return 0;
        }
    }

    /* JADX WARN: Code duplicated, block: B:100:0x0238 A[Catch: all -> 0x0221, a20 -> 0x0224, RemoteException -> 0x0227, TryCatch #12 {a20 -> 0x0224, RemoteException -> 0x0227, all -> 0x0221, blocks: (B:89:0x0212, B:102:0x0259, B:104:0x025f, B:105:0x0268, B:106:0x026f, B:96:0x022a, B:97:0x0233, B:100:0x0238, B:101:0x0249, B:107:0x0270, B:108:0x0279, B:109:0x027a, B:110:0x0283, B:118:0x0294), top: B:165:0x00f0 }] */
    /* JADX WARN: Code duplicated, block: B:101:0x0249 A[Catch: all -> 0x0221, a20 -> 0x0224, RemoteException -> 0x0227, TryCatch #12 {a20 -> 0x0224, RemoteException -> 0x0227, all -> 0x0221, blocks: (B:89:0x0212, B:102:0x0259, B:104:0x025f, B:105:0x0268, B:106:0x026f, B:96:0x022a, B:97:0x0233, B:100:0x0238, B:101:0x0249, B:107:0x0270, B:108:0x0279, B:109:0x027a, B:110:0x0283, B:118:0x0294), top: B:165:0x00f0 }] */
    /* JADX WARN: Code duplicated, block: B:104:0x025f A[Catch: all -> 0x0221, a20 -> 0x0224, RemoteException -> 0x0227, TryCatch #12 {a20 -> 0x0224, RemoteException -> 0x0227, all -> 0x0221, blocks: (B:89:0x0212, B:102:0x0259, B:104:0x025f, B:105:0x0268, B:106:0x026f, B:96:0x022a, B:97:0x0233, B:100:0x0238, B:101:0x0249, B:107:0x0270, B:108:0x0279, B:109:0x027a, B:110:0x0283, B:118:0x0294), top: B:165:0x00f0 }] */
    /* JADX WARN: Code duplicated, block: B:105:0x0268 A[Catch: all -> 0x0221, a20 -> 0x0224, RemoteException -> 0x0227, TryCatch #12 {a20 -> 0x0224, RemoteException -> 0x0227, all -> 0x0221, blocks: (B:89:0x0212, B:102:0x0259, B:104:0x025f, B:105:0x0268, B:106:0x026f, B:96:0x022a, B:97:0x0233, B:100:0x0238, B:101:0x0249, B:107:0x0270, B:108:0x0279, B:109:0x027a, B:110:0x0283, B:118:0x0294), top: B:165:0x00f0 }] */
    /* JADX WARN: Code duplicated, block: B:107:0x0270 A[Catch: all -> 0x0221, a20 -> 0x0224, RemoteException -> 0x0227, TryCatch #12 {a20 -> 0x0224, RemoteException -> 0x0227, all -> 0x0221, blocks: (B:89:0x0212, B:102:0x0259, B:104:0x025f, B:105:0x0268, B:106:0x026f, B:96:0x022a, B:97:0x0233, B:100:0x0238, B:101:0x0249, B:107:0x0270, B:108:0x0279, B:109:0x027a, B:110:0x0283, B:118:0x0294), top: B:165:0x00f0 }] */
    /* JADX WARN: Code duplicated, block: B:109:0x027a A[Catch: all -> 0x0221, a20 -> 0x0224, RemoteException -> 0x0227, TryCatch #12 {a20 -> 0x0224, RemoteException -> 0x0227, all -> 0x0221, blocks: (B:89:0x0212, B:102:0x0259, B:104:0x025f, B:105:0x0268, B:106:0x026f, B:96:0x022a, B:97:0x0233, B:100:0x0238, B:101:0x0249, B:107:0x0270, B:108:0x0279, B:109:0x027a, B:110:0x0283, B:118:0x0294), top: B:165:0x00f0 }] */
    /* JADX WARN: Code duplicated, block: B:113:0x0288  */
    /* JADX WARN: Code duplicated, block: B:135:0x02f6  */
    /* JADX WARN: Code duplicated, block: B:136:0x02fc  */
    /* JADX WARN: Code duplicated, block: B:139:0x0305  */
    /* JADX WARN: Code duplicated, block: B:144:0x0316 A[Catch: all -> 0x00b8, TryCatch #10 {all -> 0x00b8, blocks: (B:5:0x0042, B:9:0x00b1, B:16:0x00bd, B:19:0x00c3, B:31:0x00ec, B:119:0x0295, B:120:0x029c, B:128:0x02ab, B:130:0x02d3, B:132:0x02e2, B:142:0x030e, B:143:0x0315, B:123:0x029f, B:124:0x02a0, B:125:0x02a7, B:144:0x0316, B:145:0x0336, B:146:0x0337, B:147:0x0384), top: B:166:0x0042 }] */
    /* JADX WARN: Code duplicated, block: B:159:0x00f1 A[EXC_TOP_SPLITTER, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:161:0x00ec A[EXC_TOP_SPLITTER, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:167:0x0131 A[EXC_TOP_SPLITTER, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:19:0x00c3 A[Catch: all -> 0x00b8, TRY_LEAVE, TryCatch #10 {all -> 0x00b8, blocks: (B:5:0x0042, B:9:0x00b1, B:16:0x00bd, B:19:0x00c3, B:31:0x00ec, B:119:0x0295, B:120:0x029c, B:128:0x02ab, B:130:0x02d3, B:132:0x02e2, B:142:0x030e, B:143:0x0315, B:123:0x029f, B:124:0x02a0, B:125:0x02a7, B:144:0x0316, B:145:0x0336, B:146:0x0337, B:147:0x0384), top: B:166:0x0042 }] */
    /* JADX WARN: Code duplicated, block: B:22:0x00d7  */
    /* JADX WARN: Code duplicated, block: B:23:0x00db  */
    /* JADX WARN: Code duplicated, block: B:26:0x00e2  */
    /* JADX WARN: Code duplicated, block: B:29:0x00e9  */
    /* JADX WARN: Code duplicated, block: B:36:0x00f7 A[Catch: all -> 0x0284, TryCatch #1 {all -> 0x0284, blocks: (B:34:0x00f1, B:36:0x00f7, B:37:0x00f9), top: B:159:0x00f1 }] */
    /* JADX WARN: Code duplicated, block: B:39:0x00fc A[Catch: all -> 0x016f, a20 -> 0x0174, RemoteException -> 0x0179, TRY_ENTER, TryCatch #10 {a20 -> 0x0174, RemoteException -> 0x0179, all -> 0x016f, blocks: (B:33:0x00f0, B:39:0x00fc, B:41:0x0103, B:42:0x0130, B:46:0x0136, B:48:0x013e, B:50:0x0142, B:51:0x014e, B:58:0x0159, B:66:0x0193, B:68:0x019b, B:69:0x01a2, B:70:0x01a9, B:65:0x017e, B:73:0x01ac, B:74:0x01ad, B:75:0x01b4, B:76:0x01b5, B:77:0x01bc, B:80:0x01bf, B:81:0x01c0, B:83:0x01f3, B:85:0x0206, B:87:0x020e), top: B:165:0x00f0 }] */
    /* JADX WARN: Code duplicated, block: B:41:0x0103 A[Catch: all -> 0x016f, a20 -> 0x0174, RemoteException -> 0x0179, TryCatch #10 {a20 -> 0x0174, RemoteException -> 0x0179, all -> 0x016f, blocks: (B:33:0x00f0, B:39:0x00fc, B:41:0x0103, B:42:0x0130, B:46:0x0136, B:48:0x013e, B:50:0x0142, B:51:0x014e, B:58:0x0159, B:66:0x0193, B:68:0x019b, B:69:0x01a2, B:70:0x01a9, B:65:0x017e, B:73:0x01ac, B:74:0x01ad, B:75:0x01b4, B:76:0x01b5, B:77:0x01bc, B:80:0x01bf, B:81:0x01c0, B:83:0x01f3, B:85:0x0206, B:87:0x020e), top: B:165:0x00f0 }] */
    /* JADX WARN: Code duplicated, block: B:46:0x0136 A[Catch: all -> 0x016f, a20 -> 0x0174, RemoteException -> 0x0179, TRY_ENTER, TryCatch #10 {a20 -> 0x0174, RemoteException -> 0x0179, all -> 0x016f, blocks: (B:33:0x00f0, B:39:0x00fc, B:41:0x0103, B:42:0x0130, B:46:0x0136, B:48:0x013e, B:50:0x0142, B:51:0x014e, B:58:0x0159, B:66:0x0193, B:68:0x019b, B:69:0x01a2, B:70:0x01a9, B:65:0x017e, B:73:0x01ac, B:74:0x01ad, B:75:0x01b4, B:76:0x01b5, B:77:0x01bc, B:80:0x01bf, B:81:0x01c0, B:83:0x01f3, B:85:0x0206, B:87:0x020e), top: B:165:0x00f0 }] */
    /* JADX WARN: Code duplicated, block: B:76:0x01b5 A[Catch: all -> 0x016f, a20 -> 0x0174, RemoteException -> 0x0179, TryCatch #10 {a20 -> 0x0174, RemoteException -> 0x0179, all -> 0x016f, blocks: (B:33:0x00f0, B:39:0x00fc, B:41:0x0103, B:42:0x0130, B:46:0x0136, B:48:0x013e, B:50:0x0142, B:51:0x014e, B:58:0x0159, B:66:0x0193, B:68:0x019b, B:69:0x01a2, B:70:0x01a9, B:65:0x017e, B:73:0x01ac, B:74:0x01ad, B:75:0x01b4, B:76:0x01b5, B:77:0x01bc, B:80:0x01bf, B:81:0x01c0, B:83:0x01f3, B:85:0x0206, B:87:0x020e), top: B:165:0x00f0 }] */
    /* JADX WARN: Code duplicated, block: B:81:0x01c0 A[Catch: all -> 0x016f, a20 -> 0x0174, RemoteException -> 0x0179, TryCatch #10 {a20 -> 0x0174, RemoteException -> 0x0179, all -> 0x016f, blocks: (B:33:0x00f0, B:39:0x00fc, B:41:0x0103, B:42:0x0130, B:46:0x0136, B:48:0x013e, B:50:0x0142, B:51:0x014e, B:58:0x0159, B:66:0x0193, B:68:0x019b, B:69:0x01a2, B:70:0x01a9, B:65:0x017e, B:73:0x01ac, B:74:0x01ad, B:75:0x01b4, B:76:0x01b5, B:77:0x01bc, B:80:0x01bf, B:81:0x01c0, B:83:0x01f3, B:85:0x0206, B:87:0x020e), top: B:165:0x00f0 }] */
    /* JADX WARN: Code duplicated, block: B:83:0x01f3 A[Catch: all -> 0x016f, a20 -> 0x0174, RemoteException -> 0x0179, TryCatch #10 {a20 -> 0x0174, RemoteException -> 0x0179, all -> 0x016f, blocks: (B:33:0x00f0, B:39:0x00fc, B:41:0x0103, B:42:0x0130, B:46:0x0136, B:48:0x013e, B:50:0x0142, B:51:0x014e, B:58:0x0159, B:66:0x0193, B:68:0x019b, B:69:0x01a2, B:70:0x01a9, B:65:0x017e, B:73:0x01ac, B:74:0x01ad, B:75:0x01b4, B:76:0x01b5, B:77:0x01bc, B:80:0x01bf, B:81:0x01c0, B:83:0x01f3, B:85:0x0206, B:87:0x020e), top: B:165:0x00f0 }] */
    /* JADX WARN: Code duplicated, block: B:85:0x0206 A[Catch: all -> 0x016f, a20 -> 0x0174, RemoteException -> 0x0179, TryCatch #10 {a20 -> 0x0174, RemoteException -> 0x0179, all -> 0x016f, blocks: (B:33:0x00f0, B:39:0x00fc, B:41:0x0103, B:42:0x0130, B:46:0x0136, B:48:0x013e, B:50:0x0142, B:51:0x014e, B:58:0x0159, B:66:0x0193, B:68:0x019b, B:69:0x01a2, B:70:0x01a9, B:65:0x017e, B:73:0x01ac, B:74:0x01ad, B:75:0x01b4, B:76:0x01b5, B:77:0x01bc, B:80:0x01bf, B:81:0x01c0, B:83:0x01f3, B:85:0x0206, B:87:0x020e), top: B:165:0x00f0 }] */
    /* JADX WARN: Code duplicated, block: B:87:0x020e A[Catch: all -> 0x016f, a20 -> 0x0174, RemoteException -> 0x0179, TRY_LEAVE, TryCatch #10 {a20 -> 0x0174, RemoteException -> 0x0179, all -> 0x016f, blocks: (B:33:0x00f0, B:39:0x00fc, B:41:0x0103, B:42:0x0130, B:46:0x0136, B:48:0x013e, B:50:0x0142, B:51:0x014e, B:58:0x0159, B:66:0x0193, B:68:0x019b, B:69:0x01a2, B:70:0x01a9, B:65:0x017e, B:73:0x01ac, B:74:0x01ad, B:75:0x01b4, B:76:0x01b5, B:77:0x01bc, B:80:0x01bf, B:81:0x01c0, B:83:0x01f3, B:85:0x0206, B:87:0x020e), top: B:165:0x00f0 }] */
    /* JADX WARN: Code duplicated, block: B:96:0x022a A[Catch: all -> 0x0221, a20 -> 0x0224, RemoteException -> 0x0227, TryCatch #12 {a20 -> 0x0224, RemoteException -> 0x0227, all -> 0x0221, blocks: (B:89:0x0212, B:102:0x0259, B:104:0x025f, B:105:0x0268, B:106:0x026f, B:96:0x022a, B:97:0x0233, B:100:0x0238, B:101:0x0249, B:107:0x0270, B:108:0x0279, B:109:0x027a, B:110:0x0283, B:118:0x0294), top: B:165:0x00f0 }] */
    /* JADX WARN: Code duplicated, block: B:98:0x0234  */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r30v0, types: [d20] */
    /* JADX WARN: Type inference failed for: r7v2, types: [android.content.Context] */
    /* JADX WARN: Type inference failed for: r7v20 */
    /* JADX WARN: Type inference failed for: r7v3 */
    public static e20 c(Context context, d20 d20Var, String str) throws a20 {
        ?? r7;
        int i2;
        e20 e20Var;
        Cursor cursor;
        int i3;
        Boolean bool;
        yi3 yi3VarH;
        int i4;
        IObjectWrapper iObjectWrapperS1;
        Object objL1;
        yh3 yh3Var;
        nj3 nj3Var;
        yh3 yh3Var2;
        boolean z;
        IObjectWrapper iObjectWrapperS2;
        Cursor cursor2;
        Context applicationContext = context.getApplicationContext();
        if (applicationContext == null) {
            throw new a20("null application Context");
        }
        ThreadLocal threadLocal = g;
        yh3 yh3Var3 = (yh3) threadLocal.get();
        yh3 yh3Var4 = new yh3();
        threadLocal.set(yh3Var4);
        t4 t4Var = h;
        Long l = (Long) t4Var.get();
        long jLongValue = l.longValue();
        try {
            t4Var.set(Long.valueOf(SystemClock.uptimeMillis()));
            c20 c20VarG = d20Var.g(context, str, i);
            int i5 = c20VarG.localVersion;
            int i6 = c20VarG.remoteVersion;
            StringBuilder sb = new StringBuilder(str.length() + 26 + String.valueOf(i5).length() + 19 + str.length() + 1 + String.valueOf(i6).length());
            sb.append("Considering local module ");
            sb.append(str);
            sb.append(":");
            sb.append(i5);
            sb.append(" and remote module ");
            sb.append(str);
            sb.append(":");
            sb.append(i6);
            Log.i("DynamiteModule", sb.toString());
            int i7 = c20VarG.selection;
            if (i7 != 0) {
                if (i7 != -1) {
                    if (i7 == 1 || c20VarG.remoteVersion != 0) {
                        if (i7 == -1) {
                            Log.i("DynamiteModule", "Selected local version of ".concat(str));
                            e20 e20Var2 = new e20(applicationContext);
                            if (jLongValue == 0) {
                                t4Var.remove();
                            } else {
                                t4Var.set(l);
                            }
                            cursor2 = yh3Var4.zza;
                            if (cursor2 != null) {
                                cursor2.close();
                            }
                            threadLocal.set(yh3Var3);
                            return e20Var2;
                        }
                        if (i7 == 1) {
                            StringBuilder sb2 = new StringBuilder(String.valueOf(i7).length() + 36);
                            sb2.append("VersionPolicy returned invalid code:");
                            sb2.append(i7);
                            throw new a20(sb2.toString());
                        }
                        try {
                            try {
                                i3 = c20VarG.remoteVersion;
                                try {
                                    try {
                                        try {
                                            synchronized (e20.class) {
                                                try {
                                                    if (e(context)) {
                                                        throw new a20("Remote loading disabled");
                                                    }
                                                    bool = b;
                                                    if (bool != null) {
                                                        throw new a20("Failed to determine which loading route to use.");
                                                    }
                                                    if (bool.booleanValue()) {
                                                        StringBuilder sb3 = new StringBuilder(str.length() + 40 + String.valueOf(i3).length());
                                                        sb3.append("Selected remote version of ");
                                                        sb3.append(str);
                                                        sb3.append(", version >= ");
                                                        sb3.append(i3);
                                                        Log.i("DynamiteModule", sb3.toString());
                                                        synchronized (e20.class) {
                                                            nj3Var = k;
                                                        }
                                                        if (nj3Var != null) {
                                                            throw new a20("DynamiteLoaderV2 was not cached.");
                                                        }
                                                        yh3Var2 = (yh3) threadLocal.get();
                                                        if (yh3Var2 != null || yh3Var2.zza == null) {
                                                            throw new a20("No result cursor");
                                                        }
                                                        Context applicationContext2 = context.getApplicationContext();
                                                        Cursor cursor3 = yh3Var2.zza;
                                                        new m81(null);
                                                        synchronized (e20.class) {
                                                            z = e >= 2;
                                                        }
                                                        if (z) {
                                                            Log.v("DynamiteModule", "Dynamite loader version >= 2, using loadModule2NoCrashUtils");
                                                            iObjectWrapperS2 = nj3Var.t1(new m81(applicationContext2), str, i3, new m81(cursor3));
                                                        } else {
                                                            Log.w("DynamiteModule", "Dynamite loader version < 2, falling back to loadModule2");
                                                            iObjectWrapperS2 = nj3Var.s1(new m81(applicationContext2), str, i3, new m81(cursor3));
                                                        }
                                                        Context context2 = (Context) m81.l1(iObjectWrapperS2);
                                                        if (context2 == null) {
                                                            throw new a20("Failed to get module context");
                                                        }
                                                        e20Var = new e20(context2);
                                                    } else {
                                                        StringBuilder sb4 = new StringBuilder(str.length() + 40 + String.valueOf(i3).length());
                                                        sb4.append("Selected remote version of ");
                                                        sb4.append(str);
                                                        sb4.append(", version >= ");
                                                        sb4.append(i3);
                                                        Log.i("DynamiteModule", sb4.toString());
                                                        yi3VarH = h(context);
                                                        if (yi3VarH != null) {
                                                            throw new a20("Failed to create IDynamiteLoader.");
                                                        }
                                                        Parcel parcelG1 = yi3VarH.g1(yi3VarH.i1(), 6);
                                                        i4 = parcelG1.readInt();
                                                        parcelG1.recycle();
                                                        if (i4 >= 3) {
                                                            yh3Var = (yh3) threadLocal.get();
                                                            if (yh3Var != null) {
                                                                throw new a20("No cached result cursor holder");
                                                            }
                                                            iObjectWrapperS1 = yi3VarH.u1(new m81(context), str, i3, new m81(yh3Var.zza));
                                                        } else if (i4 == 2) {
                                                            Log.w("DynamiteModule", "IDynamite loader version = 2");
                                                            iObjectWrapperS1 = yi3VarH.t1(new m81(context), str, i3);
                                                        } else {
                                                            Log.w("DynamiteModule", "Dynamite loader version < 2, falling back to createModuleContext");
                                                            iObjectWrapperS1 = yi3VarH.s1(new m81(context), str, i3);
                                                        }
                                                        objL1 = m81.l1(iObjectWrapperS1);
                                                        if (objL1 != null) {
                                                            throw new a20("Failed to load remote module.");
                                                        }
                                                        e20Var = new e20((Context) objL1);
                                                    }
                                                    if (jLongValue == 0) {
                                                        h.remove();
                                                    } else {
                                                        h.set(l);
                                                    }
                                                    cursor = yh3Var4.zza;
                                                    if (cursor != null) {
                                                        cursor.close();
                                                    }
                                                    g.set(yh3Var3);
                                                    return e20Var;
                                                } catch (Throwable th) {
                                                    th = th;
                                                    throw th;
                                                }
                                            }
                                        } catch (a20 e2) {
                                            throw e2;
                                        } catch (RemoteException e3) {
                                            e = e3;
                                            throw new a20("Failed to load remote module.", e);
                                        } catch (Throwable th2) {
                                            th = th2;
                                            throw new a20("Failed to load remote module.", th);
                                        }
                                    } catch (a20 e4) {
                                        throw e4;
                                    } catch (RemoteException e5) {
                                        e = e5;
                                        throw new a20("Failed to load remote module.", e);
                                    } catch (Throwable th3) {
                                        th = th3;
                                        throw new a20("Failed to load remote module.", th);
                                    }
                                } catch (Throwable th4) {
                                    th = th4;
                                }
                            } catch (a20 e6) {
                                e = e6;
                                r7 = t4Var;
                                String message = e.getMessage();
                                StringBuilder sb5 = new StringBuilder(String.valueOf(message).length() + 30);
                                sb5.append("Failed to load remote module: ");
                                sb5.append(message);
                                Log.w("DynamiteModule", sb5.toString());
                                i2 = c20VarG.localVersion;
                                if (i2 != 0) {
                                }
                                throw new a20("Remote load failed. No local fallback found.", e);
                            }
                        } catch (a20 e7) {
                            e = e7;
                            r7 = context;
                            String message2 = e.getMessage();
                            StringBuilder sb6 = new StringBuilder(String.valueOf(message2).length() + 30);
                            sb6.append("Failed to load remote module: ");
                            sb6.append(message2);
                            Log.w("DynamiteModule", sb6.toString());
                            i2 = c20VarG.localVersion;
                            if (i2 != 0 || d20Var.g(r7, str, new l42(i2)).selection != -1) {
                                throw new a20("Remote load failed. No local fallback found.", e);
                            }
                            Log.i("DynamiteModule", "Selected local version of ".concat(str));
                            e20Var = new e20(applicationContext);
                        }
                    }
                } else if (c20VarG.localVersion != 0) {
                    i7 = -1;
                    if (i7 == 1) {
                    }
                    if (i7 == -1) {
                        Log.i("DynamiteModule", "Selected local version of ".concat(str));
                        e20 e20Var3 = new e20(applicationContext);
                        if (jLongValue == 0) {
                            t4Var.remove();
                        } else {
                            t4Var.set(l);
                        }
                        cursor2 = yh3Var4.zza;
                        if (cursor2 != null) {
                            cursor2.close();
                        }
                        threadLocal.set(yh3Var3);
                        return e20Var3;
                    }
                    if (i7 == 1) {
                        StringBuilder sb7 = new StringBuilder(String.valueOf(i7).length() + 36);
                        sb7.append("VersionPolicy returned invalid code:");
                        sb7.append(i7);
                        throw new a20(sb7.toString());
                    }
                    i3 = c20VarG.remoteVersion;
                    synchronized (e20.class) {
                        if (e(context)) {
                            throw new a20("Remote loading disabled");
                        }
                        bool = b;
                        if (bool != null) {
                            throw new a20("Failed to determine which loading route to use.");
                        }
                        if (bool.booleanValue()) {
                            StringBuilder sb8 = new StringBuilder(str.length() + 40 + String.valueOf(i3).length());
                            sb8.append("Selected remote version of ");
                            sb8.append(str);
                            sb8.append(", version >= ");
                            sb8.append(i3);
                            Log.i("DynamiteModule", sb8.toString());
                            synchronized (e20.class) {
                                nj3Var = k;
                                if (nj3Var != null) {
                                    throw new a20("DynamiteLoaderV2 was not cached.");
                                }
                                yh3Var2 = (yh3) threadLocal.get();
                                if (yh3Var2 != null) {
                                }
                                throw new a20("No result cursor");
                            }
                        }
                        StringBuilder sb9 = new StringBuilder(str.length() + 40 + String.valueOf(i3).length());
                        sb9.append("Selected remote version of ");
                        sb9.append(str);
                        sb9.append(", version >= ");
                        sb9.append(i3);
                        Log.i("DynamiteModule", sb9.toString());
                        yi3VarH = h(context);
                        if (yi3VarH != null) {
                            throw new a20("Failed to create IDynamiteLoader.");
                        }
                        Parcel parcelG2 = yi3VarH.g1(yi3VarH.i1(), 6);
                        i4 = parcelG2.readInt();
                        parcelG2.recycle();
                        if (i4 >= 3) {
                            yh3Var = (yh3) threadLocal.get();
                            if (yh3Var != null) {
                                throw new a20("No cached result cursor holder");
                            }
                            iObjectWrapperS1 = yi3VarH.u1(new m81(context), str, i3, new m81(yh3Var.zza));
                        } else if (i4 == 2) {
                            Log.w("DynamiteModule", "IDynamite loader version = 2");
                            iObjectWrapperS1 = yi3VarH.t1(new m81(context), str, i3);
                        } else {
                            Log.w("DynamiteModule", "Dynamite loader version < 2, falling back to createModuleContext");
                            iObjectWrapperS1 = yi3VarH.s1(new m81(context), str, i3);
                        }
                        objL1 = m81.l1(iObjectWrapperS1);
                        if (objL1 != null) {
                            throw new a20("Failed to load remote module.");
                        }
                        e20Var = new e20((Context) objL1);
                        if (jLongValue == 0) {
                            h.remove();
                        } else {
                            h.set(l);
                        }
                        cursor = yh3Var4.zza;
                        if (cursor != null) {
                            cursor.close();
                        }
                        g.set(yh3Var3);
                        return e20Var;
                    }
                }
            }
            int i8 = c20VarG.localVersion;
            int i9 = c20VarG.remoteVersion;
            StringBuilder sb10 = new StringBuilder(str.length() + 46 + String.valueOf(i8).length() + 23 + String.valueOf(i9).length() + 1);
            sb10.append("No acceptable module ");
            sb10.append(str);
            sb10.append(" found. Local version is ");
            sb10.append(i8);
            sb10.append(" and remote version is ");
            sb10.append(i9);
            sb10.append(".");
            throw new a20(sb10.toString());
        } catch (Throwable th5) {
            if (jLongValue == 0) {
                h.remove();
            } else {
                h.set(l);
            }
            Cursor cursor4 = yh3Var4.zza;
            if (cursor4 != null) {
                cursor4.close();
            }
            g.set(yh3Var3);
            throw th5;
        }
    }

    /* JADX WARN: Code duplicated, block: B:101:0x01a1  */
    /* JADX WARN: Code duplicated, block: B:51:0x00b3 A[Catch: all -> 0x003b, TryCatch #13 {all -> 0x003b, blocks: (B:10:0x002b, B:12:0x0037, B:52:0x00bc, B:17:0x0040, B:19:0x0047, B:21:0x004d, B:26:0x0053, B:28:0x0057, B:31:0x0060, B:33:0x0068, B:36:0x006f, B:43:0x009b, B:44:0x00a3, B:39:0x0076, B:41:0x007c, B:42:0x008d, B:47:0x00a6, B:50:0x00a9, B:51:0x00b3, B:18:0x0043), top: B:151:0x002b, inners: #0 }] */
    public static int d(Context context, String str, boolean z) {
        Throwable th;
        RemoteException e2;
        int i2;
        Cursor cursor;
        try {
            synchronized (e20.class) {
                Boolean bool = b;
                boolean z2 = true;
                Cursor cursor2 = null;
                if (bool == null) {
                    try {
                        Field declaredField = context.getApplicationContext().getClassLoader().loadClass(DynamiteModule$DynamiteLoaderClassLoader.class.getName()).getDeclaredField("sClassLoader");
                        synchronized (declaredField.getDeclaringClass()) {
                            try {
                                ClassLoader classLoader = (ClassLoader) declaredField.get(null);
                                if (classLoader == ClassLoader.getSystemClassLoader()) {
                                    bool = Boolean.FALSE;
                                } else if (classLoader != null) {
                                    try {
                                        g(classLoader);
                                    } catch (a20 unused) {
                                    }
                                    bool = Boolean.TRUE;
                                } else {
                                    if (!e(context)) {
                                        return 0;
                                    }
                                    if (d) {
                                        declaredField.set(null, ClassLoader.getSystemClassLoader());
                                        bool = Boolean.FALSE;
                                    } else {
                                        Boolean bool2 = Boolean.TRUE;
                                        if (bool2.equals(null)) {
                                            declaredField.set(null, ClassLoader.getSystemClassLoader());
                                            bool = Boolean.FALSE;
                                        } else {
                                            try {
                                                int iF = f(context, str, z, true);
                                                String str2 = c;
                                                if (str2 != null && !str2.isEmpty()) {
                                                    ClassLoader classLoaderO = nr2.o();
                                                    if (classLoaderO == null) {
                                                        if (Build.VERSION.SDK_INT >= 29) {
                                                            z10.c();
                                                            String str3 = c;
                                                            e03.g(str3);
                                                            classLoaderO = z10.b(ClassLoader.getSystemClassLoader(), str3);
                                                        } else {
                                                            String str4 = c;
                                                            e03.g(str4);
                                                            classLoaderO = new g43(str4, ClassLoader.getSystemClassLoader());
                                                        }
                                                    }
                                                    g(classLoaderO);
                                                    declaredField.set(null, classLoaderO);
                                                    b = bool2;
                                                    return iF;
                                                }
                                                return iF;
                                            } catch (a20 unused2) {
                                                declaredField.set(null, ClassLoader.getSystemClassLoader());
                                                bool = Boolean.FALSE;
                                            }
                                        }
                                    }
                                }
                                b = bool;
                            } catch (Throwable th2) {
                                throw th2;
                            }
                        }
                    } catch (ClassNotFoundException | IllegalAccessException | NoSuchFieldException e3) {
                        String string = e3.toString();
                        StringBuilder sb = new StringBuilder(string.length() + 30);
                        sb.append("Failed to load module via V2: ");
                        sb.append(string);
                        Log.w("DynamiteModule", sb.toString());
                        bool = Boolean.FALSE;
                    }
                }
                if (bool.booleanValue()) {
                    try {
                        return f(context, str, z, false);
                    } catch (a20 e4) {
                        String message = e4.getMessage();
                        StringBuilder sb2 = new StringBuilder(String.valueOf(message).length() + 42);
                        sb2.append("Failed to retrieve remote module version: ");
                        sb2.append(message);
                        Log.w("DynamiteModule", sb2.toString());
                        return 0;
                    }
                }
                yi3 yi3VarH = h(context);
                try {
                    if (yi3VarH == null) {
                        return 0;
                    }
                    try {
                        Parcel parcelG1 = yi3VarH.g1(yi3VarH.i1(), 6);
                        int i3 = parcelG1.readInt();
                        parcelG1.recycle();
                        if (i3 >= 3) {
                            ThreadLocal threadLocal = g;
                            yh3 yh3Var = (yh3) threadLocal.get();
                            if (yh3Var != null && (cursor = yh3Var.zza) != null) {
                                return cursor.getInt(0);
                            }
                            m81 m81Var = new m81(context);
                            long jLongValue = ((Long) h.get()).longValue();
                            Parcel parcelI1 = yi3VarH.i1();
                            yz2.b(parcelI1, m81Var);
                            parcelI1.writeString(str);
                            parcelI1.writeInt(z ? 1 : 0);
                            parcelI1.writeLong(jLongValue);
                            Cursor cursor3 = (Cursor) m81.l1(kr2.c(yi3VarH.g1(parcelI1, 7)));
                            if (cursor3 != null) {
                                try {
                                    if (cursor3.moveToFirst()) {
                                        i2 = cursor3.getInt(0);
                                        if (i2 > 0) {
                                            yh3 yh3Var2 = (yh3) threadLocal.get();
                                            if (yh3Var2 == null || yh3Var2.zza != null) {
                                                z2 = false;
                                            } else {
                                                yh3Var2.zza = cursor3;
                                            }
                                            cursor2 = z2 ? null : cursor3;
                                        }
                                        if (cursor2 != null) {
                                            cursor2.close();
                                        }
                                    }
                                } catch (RemoteException e5) {
                                    e2 = e5;
                                    cursor2 = cursor3;
                                    String message2 = e2.getMessage();
                                    StringBuilder sb3 = new StringBuilder(String.valueOf(message2).length() + 42);
                                    sb3.append("Failed to retrieve remote module version: ");
                                    sb3.append(message2);
                                    Log.w("DynamiteModule", sb3.toString());
                                    if (cursor2 == null) {
                                        return 0;
                                    }
                                    cursor2.close();
                                    return 0;
                                } catch (Throwable th3) {
                                    th = th3;
                                    cursor2 = cursor3;
                                    if (cursor2 != null) {
                                        cursor2.close();
                                    }
                                    throw th;
                                }
                            }
                            Log.w("DynamiteModule", "Failed to retrieve remote module version.");
                            if (cursor3 == null) {
                                return 0;
                            }
                            cursor3.close();
                            return 0;
                        }
                        if (i3 == 2) {
                            Log.w("DynamiteModule", "IDynamite loader version = 2, no high precision latency measurement.");
                            m81 m81Var2 = new m81(context);
                            Parcel parcelI2 = yi3VarH.i1();
                            yz2.b(parcelI2, m81Var2);
                            parcelI2.writeString(str);
                            parcelI2.writeInt(z ? 1 : 0);
                            Parcel parcelG2 = yi3VarH.g1(parcelI2, 5);
                            i2 = parcelG2.readInt();
                            parcelG2.recycle();
                        } else {
                            Log.w("DynamiteModule", "IDynamite loader version < 2, falling back to getModuleVersion2");
                            m81 m81Var3 = new m81(context);
                            Parcel parcelI3 = yi3VarH.i1();
                            yz2.b(parcelI3, m81Var3);
                            parcelI3.writeString(str);
                            parcelI3.writeInt(z ? 1 : 0);
                            Parcel parcelG3 = yi3VarH.g1(parcelI3, 3);
                            i2 = parcelG3.readInt();
                            parcelG3.recycle();
                        }
                        return i2;
                    } catch (RemoteException e6) {
                        e2 = e6;
                    }
                } catch (Throwable th4) {
                    th = th4;
                }
            }
        } catch (Throwable th5) {
            try {
                e03.g(context);
            } catch (Exception e7) {
                Log.e("CrashUtils", "Error adding exception to DropBox!", e7);
            }
            throw th5;
        }
    }

    public static boolean e(Context context) {
        ApplicationInfo applicationInfo;
        Boolean bool = Boolean.TRUE;
        if (bool.equals(null) || bool.equals(f)) {
            return true;
        }
        boolean z = false;
        if (f == null) {
            ProviderInfo providerInfoResolveContentProvider = context.getPackageManager().resolveContentProvider("com.google.android.gms.chimera", Build.VERSION.SDK_INT >= 29 ? 268435456 : 0);
            if (GoogleApiAvailabilityLight.getInstance().isGooglePlayServicesAvailable(context, 10000000) == 0 && providerInfoResolveContentProvider != null && "com.google.android.gms".equals(providerInfoResolveContentProvider.packageName)) {
                z = true;
            }
            f = Boolean.valueOf(z);
            if (z && (applicationInfo = providerInfoResolveContentProvider.applicationInfo) != null && (applicationInfo.flags & 129) == 0) {
                Log.i("DynamiteModule", "Non-system-image GmsCore APK, forcing V1");
                d = true;
            }
        }
        if (!z) {
            Log.e("DynamiteModule", "Invalid GmsCore APK, remote loading disabled.");
        }
        return z;
    }

    /* JADX WARN: Code duplicated, block: B:85:0x013a A[PHI: r3
  0x013a: PHI (r3v4 boolean) = (r3v3 boolean), (r3v6 boolean) binds: [B:58:0x00f1, B:83:0x0137] A[DONT_GENERATE, DONT_INLINE]] */
    public static int f(Context context, String str, boolean z, boolean z2) throws Throwable {
        Exception exc;
        Throwable th;
        MatrixCursor matrixCursor;
        boolean z3;
        MatrixCursor matrixCursor2 = null;
        try {
            try {
                boolean z4 = true;
                Uri uriBuild = new Uri.Builder().scheme("content").authority("com.google.android.gms.chimera").path(true != z ? "api" : "api_force_staging").appendPath(str).appendQueryParameter("requestStartUptime", String.valueOf(((Long) h.get()).longValue())).build();
                ContentProviderClient contentProviderClientAcquireUnstableContentProviderClient = context.getContentResolver().acquireUnstableContentProviderClient(uriBuild);
                boolean z5 = false;
                if (contentProviderClientAcquireUnstableContentProviderClient == null) {
                    matrixCursor = null;
                } else {
                    try {
                        Cursor cursorQuery = contentProviderClientAcquireUnstableContentProviderClient.query(uriBuild, null, null, null, null);
                        if (cursorQuery == null) {
                            contentProviderClientAcquireUnstableContentProviderClient.release();
                            matrixCursor = null;
                        } else {
                            try {
                                int count = cursorQuery.getCount();
                                int columnCount = cursorQuery.getColumnCount();
                                matrixCursor = new MatrixCursor(cursorQuery.getColumnNames(), count);
                                for (int i2 = 0; i2 < count; i2++) {
                                    if (!cursorQuery.moveToPosition(i2)) {
                                        throw new RemoteException("Cursor read incomplete (ContentProvider dead?)");
                                    }
                                    Object[] objArr = new Object[columnCount];
                                    for (int i3 = 0; i3 < columnCount; i3++) {
                                        int type = cursorQuery.getType(i3);
                                        if (type == 0) {
                                            objArr[i3] = null;
                                        } else if (type == 1) {
                                            objArr[i3] = Long.valueOf(cursorQuery.getLong(i3));
                                        } else if (type == 2) {
                                            objArr[i3] = Double.valueOf(cursorQuery.getDouble(i3));
                                        } else if (type == 3) {
                                            objArr[i3] = cursorQuery.getString(i3);
                                        } else {
                                            if (type != 4) {
                                                throw new RemoteException("Unknown column type");
                                            }
                                            objArr[i3] = cursorQuery.getBlob(i3);
                                        }
                                    }
                                    matrixCursor.addRow(objArr);
                                }
                                cursorQuery.close();
                                contentProviderClientAcquireUnstableContentProviderClient.release();
                            } catch (Throwable th2) {
                                try {
                                    cursorQuery.close();
                                    throw th2;
                                } catch (Throwable th3) {
                                    th2.addSuppressed(th3);
                                    throw th2;
                                }
                            }
                        }
                    } catch (RemoteException unused) {
                    } catch (Throwable th4) {
                        contentProviderClientAcquireUnstableContentProviderClient.release();
                        throw th4;
                    }
                }
                if (matrixCursor != null) {
                    try {
                        if (matrixCursor.moveToFirst()) {
                            int i4 = matrixCursor.getInt(0);
                            if (i4 > 0) {
                                synchronized (e20.class) {
                                    try {
                                        c = matrixCursor.getString(2);
                                        int columnIndex = matrixCursor.getColumnIndex("loaderVersion");
                                        if (columnIndex >= 0) {
                                            e = matrixCursor.getInt(columnIndex);
                                        }
                                        int columnIndex2 = matrixCursor.getColumnIndex("disableStandaloneDynamiteLoader2");
                                        if (columnIndex2 >= 0) {
                                            z3 = matrixCursor.getInt(columnIndex2) != 0;
                                            d = z3;
                                        } else {
                                            z3 = false;
                                        }
                                    } catch (Throwable th5) {
                                        throw th5;
                                    }
                                }
                                yh3 yh3Var = (yh3) g.get();
                                if (yh3Var == null || yh3Var.zza != null) {
                                    z4 = false;
                                } else {
                                    yh3Var.zza = matrixCursor;
                                }
                                z5 = z3;
                                matrixCursor2 = z4 ? null : matrixCursor;
                            }
                            if (z2 && z5) {
                                throw new a20("forcing fallback to container DynamiteLoader impl");
                            }
                            if (matrixCursor2 != null) {
                                matrixCursor2.close();
                            }
                            return i4;
                        }
                    } catch (Exception e2) {
                        exc = e2;
                        if (exc instanceof a20) {
                            throw exc;
                        }
                        String message = exc.getMessage();
                        StringBuilder sb = new StringBuilder(String.valueOf(message).length() + 25);
                        sb.append("V2 version check failed: ");
                        sb.append(message);
                        throw new a20(sb.toString(), exc);
                    } catch (Throwable th6) {
                        th = th6;
                        matrixCursor2 = matrixCursor;
                        if (matrixCursor2 == null) {
                            throw th;
                        }
                        matrixCursor2.close();
                        throw th;
                    }
                }
                Log.w("DynamiteModule", "Failed to retrieve remote module version.");
                throw new a20("Failed to connect to dynamite module ContentResolver.");
            } catch (Exception e3) {
                exc = e3;
            }
        } catch (Throwable th7) {
            th = th7;
        }
    }

    public static void g(ClassLoader classLoader) throws a20 {
        try {
            nj3 nj3Var = null;
            IBinder iBinder = (IBinder) classLoader.loadClass("com.google.android.gms.dynamiteloader.DynamiteLoaderV2").getConstructor(null).newInstance(null);
            if (iBinder != null) {
                IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.dynamite.IDynamiteLoaderV2");
                nj3Var = iInterfaceQueryLocalInterface instanceof nj3 ? (nj3) iInterfaceQueryLocalInterface : new nj3(iBinder, "com.google.android.gms.dynamite.IDynamiteLoaderV2", (byte) 1);
            }
            k = nj3Var;
        } catch (ClassNotFoundException | IllegalAccessException | InstantiationException | NoSuchMethodException | InvocationTargetException e2) {
            throw new a20("Failed to instantiate dynamite loader", e2);
        }
    }

    public static yi3 h(Context context) {
        yi3 yi3Var;
        synchronized (e20.class) {
            yi3 yi3Var2 = j;
            if (yi3Var2 != null) {
                return yi3Var2;
            }
            try {
                IBinder iBinder = (IBinder) context.createPackageContext("com.google.android.gms", 3).getClassLoader().loadClass("com.google.android.gms.chimera.container.DynamiteLoaderImpl").newInstance();
                if (iBinder == null) {
                    yi3Var = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.dynamite.IDynamiteLoader");
                    yi3Var = iInterfaceQueryLocalInterface instanceof yi3 ? (yi3) iInterfaceQueryLocalInterface : new yi3(iBinder, "com.google.android.gms.dynamite.IDynamiteLoader", (byte) 1);
                }
                if (yi3Var != null) {
                    j = yi3Var;
                    return yi3Var;
                }
            } catch (Exception e2) {
                String message = e2.getMessage();
                StringBuilder sb = new StringBuilder(String.valueOf(message).length() + 45);
                sb.append("Failed to load IDynamiteLoader from GmsCore: ");
                sb.append(message);
                Log.e("DynamiteModule", sb.toString());
            }
            return null;
        }
    }

    public final IBinder b(String str) {
        try {
            return (IBinder) this.a.getClassLoader().loadClass(str).newInstance();
        } catch (ClassNotFoundException | IllegalAccessException | InstantiationException e2) {
            throw new a20("Failed to instantiate module class: ".concat(str), e2);
        }
    }
}
