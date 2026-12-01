package defpackage;

import android.content.Context;
import android.content.pm.PackageManager;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import android.util.Log;
import com.google.android.gms.maps.MapsInitializer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class h03 {
    public static Context a;
    public static h73 b;

    public static h73 a(Context context, MapsInitializer.Renderer renderer) throws xg0 {
        e03.g(context);
        Log.d("h03", "preferredRenderer: ".concat(String.valueOf(renderer)));
        h73 h73Var = b;
        if (h73Var != null) {
            return h73Var;
        }
        String str = zg0.GMS_ERROR_DIALOG;
        int iA = ah0.a(context, 13400000);
        if (iA != 0) {
            throw new xg0(iA);
        }
        h73 h73VarC = c(context, renderer);
        b = h73VarC;
        try {
            Parcel parcelH1 = h73VarC.h1(h73VarC.i1(), 9);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            String packageName = context.getPackageName();
            if (i != 2 || packageName.equals("com.google.android.apps.photos")) {
                Log.d("h03", "not early loading native code");
            } else {
                Log.d("h03", "early loading native code");
                try {
                    h73 h73Var2 = b;
                    m81 m81Var = new m81(b(context, renderer));
                    Parcel parcelI1 = h73Var2.i1();
                    qz2.d(parcelI1, m81Var);
                    h73Var2.l1(parcelI1, 11);
                } catch (RemoteException e) {
                    ui2.g(e);
                    return null;
                } catch (UnsatisfiedLinkError unused) {
                    Log.w("h03", "Caught UnsatisfiedLinkError attempting to load the LATEST renderer's native library. Attempting to use the LEGACY renderer instead.");
                    a = null;
                    b = c(context, MapsInitializer.Renderer.LEGACY);
                }
            }
            try {
                h73 h73Var3 = b;
                m81 m81Var2 = new m81(b(context, renderer).getResources());
                Parcel parcelI2 = h73Var3.i1();
                qz2.d(parcelI2, m81Var2);
                parcelI2.writeInt(19020000);
                h73Var3.l1(parcelI2, 6);
                return b;
            } catch (RemoteException e2) {
                ui2.g(e2);
                return null;
            }
        } catch (RemoteException e3) {
            ui2.g(e3);
            return null;
        }
    }

    public static Context b(Context context, MapsInitializer.Renderer renderer) {
        Context contextCreatePackageContext;
        Context context2 = a;
        if (context2 == null) {
            String str = renderer == MapsInitializer.Renderer.LEGACY ? "com.google.android.gms.maps_legacy_dynamite" : "com.google.android.gms.maps_core_dynamite";
            context2 = null;
            try {
                contextCreatePackageContext = e20.c(context, e20.PREFER_REMOTE, str).a;
            } catch (Exception e) {
                try {
                    if (str.equals("com.google.android.gms.maps_dynamite")) {
                        Log.e("h03", "Failed to load maps module, use pre-Chimera", e);
                        String str2 = zg0.GMS_ERROR_DIALOG;
                        contextCreatePackageContext = context.createPackageContext("com.google.android.gms", 3);
                    } else {
                        try {
                            Log.d("h03", "Attempting to load maps_dynamite again.");
                            contextCreatePackageContext = e20.c(context, e20.PREFER_REMOTE, "com.google.android.gms.maps_dynamite").a;
                        } catch (Exception e2) {
                            Log.e("h03", "Failed to load maps module, use pre-Chimera", e2);
                            String str3 = zg0.GMS_ERROR_DIALOG;
                            contextCreatePackageContext = context.createPackageContext("com.google.android.gms", 3);
                        }
                    }
                } catch (PackageManager.NameNotFoundException unused) {
                    contextCreatePackageContext = null;
                }
            }
            a = contextCreatePackageContext;
            if (contextCreatePackageContext != null) {
                return contextCreatePackageContext;
            }
            t31.b("Unable to load maps module, maps container context is null");
        }
        return context2;
    }

    public static h73 c(Context context, MapsInitializer.Renderer renderer) {
        Log.i("h03", "Making Creator dynamically");
        ClassLoader classLoader = b(context, renderer).getClassLoader();
        try {
            e03.g(classLoader);
            Class<?> clsLoadClass = classLoader.loadClass("com.google.android.gms.maps.internal.CreatorImpl");
            try {
                IBinder iBinder = (IBinder) clsLoadClass.newInstance();
                if (iBinder != null) {
                    IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.maps.internal.ICreator");
                    return iInterfaceQueryLocalInterface instanceof h73 ? (h73) iInterfaceQueryLocalInterface : new h73(iBinder, "com.google.android.gms.maps.internal.ICreator", (byte) 3);
                }
                t31.b("Unable to load maps module, IBinder for com.google.android.gms.maps.internal.CreatorImpl is null");
                return null;
            } catch (IllegalAccessException e) {
                throw new IllegalStateException("Unable to call the default constructor of ".concat(clsLoadClass.getName()), e);
            } catch (InstantiationException e2) {
                throw new IllegalStateException("Unable to instantiate the dynamic class ".concat(clsLoadClass.getName()), e2);
            }
        } catch (ClassNotFoundException e3) {
            v20.j("Unable to find dynamic class com.google.android.gms.maps.internal.CreatorImpl", e3);
            return null;
        }
    }
}
