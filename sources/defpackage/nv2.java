package defpackage;

import android.os.Parcel;
import android.os.RemoteException;
import com.google.ads.mediation.admob.AdMobAdapter;
import com.google.android.gms.ads.mediation.customevent.CustomEventAdapter;
import com.google.android.gms.ads.mediation.rtb.RtbAdapter;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class nv2 extends rq2 implements rv2 {
    public nv2() {
        super("com.google.android.gms.ads.internal.mediation.client.IAdapterCreator");
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r2v0 */
    /* JADX WARN: Type inference failed for: r2v2, types: [int] */
    /* JADX WARN: Type inference failed for: r2v5, types: [int] */
    /* JADX WARN: Type inference failed for: r2v7 */
    /* JADX WARN: Type inference failed for: r2v8 */
    /* JADX WARN: Type inference failed for: r2v9 */
    /* JADX WARN: Type inference failed for: r8v0, types: [android.os.Parcel] */
    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) throws RemoteException {
        bw2 bw2Var;
        bw2 bw2Var2;
        ?? IsAssignableFrom = 0;
        ?? IsAssignableFrom2 = 0;
        if (i == 1) {
            String string = parcel.readString();
            sq2.b(parcel);
            try {
                try {
                    Class<?> cls = Class.forName(string, false, nv2.class.getClassLoader());
                    if (cz0.class.isAssignableFrom(cls)) {
                        bw2Var2 = new bw2((cz0) cls.getDeclaredConstructor(null).newInstance(null));
                    } else {
                        if (!v3.class.isAssignableFrom(cls)) {
                            li3.e("Could not instantiate mediation adapter: " + string + " (not a valid adapter).");
                            throw new RemoteException();
                        }
                        bw2Var2 = new bw2((v3) cls.getDeclaredConstructor(null).newInstance(null));
                    }
                } catch (Throwable unused) {
                    li3.b("Reflection failed, retrying using direct instantiation");
                    if (!"com.google.ads.mediation.admob.AdMobAdapter".equals(string)) {
                        if ("com.google.android.gms.ads.mediation.customevent.CustomEventAdapter".equals(string)) {
                            bw2Var = new bw2(new CustomEventAdapter());
                        }
                        ui2.h();
                        return false;
                    }
                    bw2Var = new bw2(new AdMobAdapter());
                    bw2Var2 = bw2Var;
                }
                parcel2.writeNoException();
                sq2.e(parcel2, bw2Var2);
            } catch (Throwable th) {
                li3.f("Could not instantiate mediation adapter: " + string + ". ", th);
                ui2.h();
                return false;
            }
        } else if (i == 2) {
            String string2 = parcel.readString();
            sq2.b(parcel);
            try {
                IsAssignableFrom2 = fu.class.isAssignableFrom(Class.forName(string2, false, nv2.class.getClassLoader()));
            } catch (Throwable unused2) {
                li3.e("Could not load custom event implementation class: " + string2 + ", trying Adapter implementation class.");
            }
            parcel2.writeNoException();
            parcel2.writeInt(IsAssignableFrom2);
        } else {
            if (i == 3) {
                String string3 = parcel.readString();
                sq2.b(parcel);
                try {
                    tr2 tr2Var = new tr2((RtbAdapter) Class.forName(string3, false, pw2.class.getClassLoader()).getDeclaredConstructor(null).newInstance(null));
                    parcel2.writeNoException();
                    sq2.e(parcel2, tr2Var);
                    return true;
                } catch (Throwable unused3) {
                    ui2.h();
                    return false;
                }
            }
            if (i != 4) {
                return false;
            }
            String string4 = parcel.readString();
            sq2.b(parcel);
            try {
                IsAssignableFrom = v3.class.isAssignableFrom(Class.forName(string4, false, nv2.class.getClassLoader()));
            } catch (Throwable unused4) {
                li3.e("Could not load custom event implementation class as Adapter: " + string4 + ", assuming old custom event implementation.");
            }
            parcel2.writeNoException();
            parcel2.writeInt(IsAssignableFrom);
        }
        return true;
    }
}
