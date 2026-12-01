package defpackage;

import android.app.PendingIntent;
import android.content.Context;
import android.location.Location;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Looper;
import android.os.Parcel;
import com.google.android.gms.common.Feature;
import com.google.android.gms.common.api.internal.ConnectionCallbacks;
import com.google.android.gms.common.api.internal.ListenerHolder;
import com.google.android.gms.common.api.internal.OnConnectionFailedListener;
import com.google.android.gms.location.DeviceOrientationRequest;
import com.google.android.gms.location.GeofencingRequest;
import com.google.android.gms.location.LastLocationRequest;
import com.google.android.gms.location.LocationAvailability;
import com.google.android.gms.location.LocationRequest;
import com.google.android.gms.tasks.TaskCompletionSource;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e73 extends vg0 {
    public static final /* synthetic */ int zze = 0;
    public final qv1 D;
    public final qv1 E;
    public final qv1 F;

    public e73(Context context, Looper looper, xq2 xq2Var, ConnectionCallbacks connectionCallbacks, OnConnectionFailedListener onConnectionFailedListener) {
        super(context, looper, 23, xq2Var, connectionCallbacks, onConnectionFailedListener);
        this.D = new qv1(0);
        this.E = new qv1(0);
        this.F = new qv1(0);
    }

    public final void A(TaskCompletionSource taskCompletionSource) {
        if (!r(qi3.zzg)) {
            dm3 dm3Var = (dm3) d();
            Parcel parcelI1 = dm3Var.i1();
            int i = pz2.zza;
            parcelI1.writeInt(1);
            dm3Var.l1(parcelI1, 12);
            taskCompletionSource.setResult(null);
            return;
        }
        dm3 dm3Var2 = (dm3) d();
        i53 i53Var = new i53(null, taskCompletionSource);
        Parcel parcelI2 = dm3Var2.i1();
        int i2 = pz2.zza;
        parcelI2.writeInt(1);
        parcelI2.writeStrongBinder(i53Var);
        dm3Var2.l1(parcelI2, 84);
    }

    public final void B(TaskCompletionSource taskCompletionSource) {
        if (!r(qi3.zzg)) {
            dm3 dm3Var = (dm3) d();
            Parcel parcelI1 = dm3Var.i1();
            int i = pz2.zza;
            parcelI1.writeInt(0);
            dm3Var.l1(parcelI1, 12);
            taskCompletionSource.setResult(Boolean.TRUE);
            return;
        }
        dm3 dm3Var2 = (dm3) d();
        i53 i53Var = new i53(Boolean.TRUE, taskCompletionSource);
        Parcel parcelI2 = dm3Var2.i1();
        int i2 = pz2.zza;
        parcelI2.writeInt(0);
        parcelI2.writeStrongBinder(i53Var);
        dm3Var2.l1(parcelI2, 84);
    }

    @Override // defpackage.ne
    public final IInterface a(IBinder iBinder) {
        if (iBinder == null) {
            return null;
        }
        IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.location.internal.IGoogleLocationManagerService");
        return iInterfaceQueryLocalInterface instanceof dm3 ? (dm3) iInterfaceQueryLocalInterface : new dm3(iBinder, "com.google.android.gms.location.internal.IGoogleLocationManagerService", (byte) 2);
    }

    @Override // defpackage.ne
    public final Feature[] b() {
        return qi3.zzp;
    }

    @Override // defpackage.ne
    public final String e() {
        return "com.google.android.gms.location.internal.IGoogleLocationManagerService";
    }

    @Override // defpackage.ne
    public final String f() {
        return "com.google.android.location.internal.GoogleLocationManagerService.START";
    }

    @Override // defpackage.ne, com.google.android.gms.common.api.Api.Client
    public final int getMinApkVersion() {
        return 11717000;
    }

    @Override // defpackage.ne
    public final void i(int i) {
        super.i(i);
        synchronized (this.D) {
            this.D.clear();
        }
        synchronized (this.E) {
            this.E.clear();
        }
        synchronized (this.F) {
            this.F.clear();
        }
    }

    public final void m(Location location, TaskCompletionSource taskCompletionSource) {
        if (!r(qi3.zzh)) {
            dm3 dm3Var = (dm3) d();
            Parcel parcelI1 = dm3Var.i1();
            pz2.b(parcelI1, location);
            dm3Var.l1(parcelI1, 13);
            taskCompletionSource.setResult(null);
            return;
        }
        dm3 dm3Var2 = (dm3) d();
        i53 i53Var = new i53(null, taskCompletionSource);
        Parcel parcelI2 = dm3Var2.i1();
        pz2.b(parcelI2, location);
        parcelI2.writeStrongBinder(i53Var);
        dm3Var2.l1(parcelI2, 85);
    }

    public final void n(ListenerHolder listenerHolder, DeviceOrientationRequest deviceOrientationRequest, TaskCompletionSource taskCompletionSource) {
        ListenerHolder.ListenerKey listenerKey = listenerHolder.getListenerKey();
        Objects.requireNonNull(listenerKey);
        synchronized (this.F) {
            try {
                t53 t53Var = (t53) this.F.get(listenerKey);
                if (t53Var == null) {
                    t53Var = new t53("com.google.android.gms.location.IDeviceOrientationListener", (byte) 3);
                    t53Var.c = listenerHolder;
                    this.F.put(listenerKey, t53Var);
                } else {
                    t53Var.k1(listenerHolder);
                }
                dm3 dm3Var = (dm3) d();
                ff3 ff3Var = new ff3(1, new dd3(deviceOrientationRequest, dd3.d, null), t53Var, new p43(null, taskCompletionSource));
                Parcel parcelI1 = dm3Var.i1();
                pz2.b(parcelI1, ff3Var);
                dm3Var.l1(parcelI1, 75);
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void o(ListenerHolder.ListenerKey listenerKey, TaskCompletionSource taskCompletionSource) {
        synchronized (this.F) {
            try {
                t53 t53Var = (t53) this.F.remove(listenerKey);
                if (t53Var == null) {
                    taskCompletionSource.setResult(Boolean.FALSE);
                    return;
                }
                t53Var.a();
                dm3 dm3Var = (dm3) d();
                ff3 ff3Var = new ff3(2, null, t53Var, new p43(Boolean.TRUE, taskCompletionSource));
                Parcel parcelI1 = dm3Var.i1();
                pz2.b(parcelI1, ff3Var);
                dm3Var.l1(parcelI1, 75);
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void p(GeofencingRequest geofencingRequest, PendingIntent pendingIntent, TaskCompletionSource taskCompletionSource) {
        if (r(qi3.zzn)) {
            dm3 dm3Var = (dm3) d();
            i53 i53Var = new i53(null, taskCompletionSource);
            Parcel parcelI1 = dm3Var.i1();
            pz2.b(parcelI1, geofencingRequest);
            pz2.b(parcelI1, pendingIntent);
            parcelI1.writeStrongBinder(i53Var);
            dm3Var.l1(parcelI1, 97);
            return;
        }
        dm3 dm3Var2 = (dm3) d();
        y43 y43Var = new y43(taskCompletionSource, (byte) 0);
        Parcel parcelI2 = dm3Var2.i1();
        pz2.b(parcelI2, geofencingRequest);
        pz2.b(parcelI2, pendingIntent);
        parcelI2.writeStrongBinder(y43Var);
        dm3Var2.l1(parcelI2, 57);
    }

    public final void q(w83 w83Var, TaskCompletionSource taskCompletionSource) {
        if (r(qi3.zzn)) {
            dm3 dm3Var = (dm3) d();
            i53 i53Var = new i53(null, taskCompletionSource);
            Parcel parcelI1 = dm3Var.i1();
            pz2.b(parcelI1, w83Var);
            parcelI1.writeStrongBinder(i53Var);
            dm3Var.l1(parcelI1, 98);
            return;
        }
        dm3 dm3Var2 = (dm3) d();
        y43 y43Var = new y43(taskCompletionSource, (byte) 0);
        Parcel parcelI2 = dm3Var2.i1();
        pz2.b(parcelI2, w83Var);
        parcelI2.writeStrongBinder(y43Var);
        dm3Var2.l1(parcelI2, 74);
    }

    public final boolean r(Feature feature) {
        Feature feature2;
        Feature[] availableFeatures = getAvailableFeatures();
        if (availableFeatures != null) {
            int i = 0;
            while (true) {
                if (i >= availableFeatures.length) {
                    feature2 = null;
                    break;
                }
                feature2 = availableFeatures[i];
                if (feature.getName().equals(feature2.getName())) {
                    break;
                }
                i++;
            }
            if (feature2 != null && feature2.getVersion() >= feature.getVersion()) {
                return true;
            }
        }
        return false;
    }

    public final void s(mm2 mm2Var, TaskCompletionSource taskCompletionSource) {
        if (r(qi3.zzj)) {
            dm3 dm3Var = (dm3) d();
            a83 a83Var = new a83(5, null, new y43(taskCompletionSource, (byte) 2), null, null);
            Parcel parcelI1 = dm3Var.i1();
            pz2.b(parcelI1, mm2Var);
            pz2.b(parcelI1, a83Var);
            dm3Var.l1(parcelI1, 91);
            return;
        }
        dm3 dm3Var2 = (dm3) d();
        String packageName = this.h.getPackageName();
        Parcel parcelI2 = dm3Var2.i1();
        parcelI2.writeString(packageName);
        Parcel parcelJ1 = dm3Var2.j1(parcelI2, 34);
        LocationAvailability locationAvailability = (LocationAvailability) pz2.a(parcelJ1, LocationAvailability.CREATOR);
        parcelJ1.recycle();
        taskCompletionSource.setResult(locationAvailability);
    }

    public final void t(LastLocationRequest lastLocationRequest, TaskCompletionSource taskCompletionSource) {
        if (r(qi3.zzj)) {
            dm3 dm3Var = (dm3) d();
            a83 a83Var = new a83(4, null, new y43(taskCompletionSource, (byte) 1), null, null);
            Parcel parcelI1 = dm3Var.i1();
            pz2.b(parcelI1, lastLocationRequest);
            pz2.b(parcelI1, a83Var);
            dm3Var.l1(parcelI1, 90);
            return;
        }
        if (!r(qi3.zzf)) {
            dm3 dm3Var2 = (dm3) d();
            Parcel parcelJ1 = dm3Var2.j1(dm3Var2.i1(), 7);
            Location location = (Location) pz2.a(parcelJ1, Location.CREATOR);
            parcelJ1.recycle();
            taskCompletionSource.setResult(location);
            return;
        }
        dm3 dm3Var3 = (dm3) d();
        y43 y43Var = new y43(taskCompletionSource, (byte) 1);
        Parcel parcelI2 = dm3Var3.i1();
        pz2.b(parcelI2, lastLocationRequest);
        parcelI2.writeStrongBinder(y43Var);
        dm3Var3.l1(parcelI2, 82);
    }

    public final void u(u53 u53Var, LocationRequest locationRequest, TaskCompletionSource taskCompletionSource) {
        a73 a73Var;
        ListenerHolder listenerHolderA = u53Var.a();
        ListenerHolder.ListenerKey listenerKey = listenerHolderA.getListenerKey();
        Objects.requireNonNull(listenerKey);
        boolean zR = r(qi3.zzj);
        synchronized (this.D) {
            try {
                a73 a73Var2 = (a73) this.D.get(listenerKey);
                if (a73Var2 == null || zR) {
                    a73 a73Var3 = new a73(u53Var);
                    this.D.put(listenerKey, a73Var3);
                    a73Var = a73Var3;
                } else {
                    a73Var2.c.c(listenerHolderA);
                    a73Var = a73Var2;
                    a73Var2 = null;
                }
                if (zR) {
                    ((dm3) d()).t1(new a83(1, a73Var2 == null ? null : a73Var2, a73Var, null, listenerKey.toIdString()), locationRequest, new i53(null, taskCompletionSource));
                } else {
                    a73 a73Var4 = a73Var;
                    ((dm3) d()).s1(new k83(1, new e83(locationRequest, null, false, false, false, false, hu0.MAX_VALUE), a73Var4, null, null, new p43(taskCompletionSource, a73Var4, (byte) 2), listenerKey.toIdString()));
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void v(u53 u53Var, LocationRequest locationRequest, TaskCompletionSource taskCompletionSource) {
        n63 n63Var;
        ListenerHolder listenerHolderA = u53Var.a();
        ListenerHolder.ListenerKey listenerKey = listenerHolderA.getListenerKey();
        Objects.requireNonNull(listenerKey);
        boolean zR = r(qi3.zzj);
        synchronized (this.E) {
            try {
                n63 n63Var2 = (n63) this.E.get(listenerKey);
                if (n63Var2 == null || zR) {
                    n63 n63Var3 = new n63(u53Var);
                    this.E.put(listenerKey, n63Var3);
                    n63Var = n63Var3;
                } else {
                    n63Var2.c.c(listenerHolderA);
                    n63Var = n63Var2;
                    n63Var2 = null;
                }
                if (zR) {
                    ((dm3) d()).t1(new a83(2, n63Var2 == null ? null : n63Var2, n63Var, null, listenerKey.toIdString()), locationRequest, new i53(null, taskCompletionSource));
                } else {
                    n63 n63Var4 = n63Var;
                    ((dm3) d()).s1(new k83(1, new e83(locationRequest, null, false, false, false, false, hu0.MAX_VALUE), null, n63Var4, null, new p43(taskCompletionSource, n63Var4, (byte) 0), listenerKey.toIdString()));
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void w(PendingIntent pendingIntent, LocationRequest locationRequest, TaskCompletionSource taskCompletionSource) {
        if (r(qi3.zzj)) {
            ((dm3) d()).t1(new a83(3, null, null, pendingIntent, null), locationRequest, new i53(null, taskCompletionSource));
            return;
        }
        dm3 dm3Var = (dm3) d();
        e83 e83Var = new e83(locationRequest, null, false, false, false, false, hu0.MAX_VALUE);
        p43 p43Var = new p43(null, taskCompletionSource);
        int iHashCode = pendingIntent.hashCode();
        StringBuilder sb = new StringBuilder(String.valueOf(iHashCode).length() + 14);
        sb.append("PendingIntent@");
        sb.append(iHashCode);
        dm3Var.s1(new k83(1, e83Var, null, null, pendingIntent, p43Var, sb.toString()));
    }

    public final void x(ListenerHolder.ListenerKey listenerKey, boolean z, TaskCompletionSource taskCompletionSource) {
        synchronized (this.D) {
            try {
                a73 a73Var = (a73) this.D.remove(listenerKey);
                if (a73Var == null) {
                    taskCompletionSource.setResult(Boolean.FALSE);
                    return;
                }
                a73Var.c.a().clear();
                if (!z) {
                    taskCompletionSource.setResult(Boolean.TRUE);
                } else if (r(qi3.zzj)) {
                    dm3 dm3Var = (dm3) d();
                    int iIdentityHashCode = System.identityHashCode(a73Var);
                    StringBuilder sb = new StringBuilder(String.valueOf(iIdentityHashCode).length() + 18);
                    sb.append("ILocationListener@");
                    sb.append(iIdentityHashCode);
                    a83 a83Var = new a83(1, null, a73Var, null, sb.toString());
                    i53 i53Var = new i53(Boolean.TRUE, taskCompletionSource);
                    Parcel parcelI1 = dm3Var.i1();
                    pz2.b(parcelI1, a83Var);
                    parcelI1.writeStrongBinder(i53Var);
                    dm3Var.l1(parcelI1, 89);
                } else {
                    ((dm3) d()).s1(new k83(2, null, a73Var, null, null, new p43(Boolean.TRUE, taskCompletionSource), null));
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void y(ListenerHolder.ListenerKey listenerKey, boolean z, TaskCompletionSource taskCompletionSource) {
        synchronized (this.E) {
            try {
                n63 n63Var = (n63) this.E.remove(listenerKey);
                if (n63Var == null) {
                    taskCompletionSource.setResult(Boolean.FALSE);
                    return;
                }
                n63Var.c.a().clear();
                if (!z) {
                    taskCompletionSource.setResult(Boolean.TRUE);
                } else if (r(qi3.zzj)) {
                    dm3 dm3Var = (dm3) d();
                    int iIdentityHashCode = System.identityHashCode(n63Var);
                    StringBuilder sb = new StringBuilder(String.valueOf(iIdentityHashCode).length() + 18);
                    sb.append("ILocationCallback@");
                    sb.append(iIdentityHashCode);
                    a83 a83Var = new a83(2, null, n63Var, null, sb.toString());
                    i53 i53Var = new i53(Boolean.TRUE, taskCompletionSource);
                    Parcel parcelI1 = dm3Var.i1();
                    pz2.b(parcelI1, a83Var);
                    parcelI1.writeStrongBinder(i53Var);
                    dm3Var.l1(parcelI1, 89);
                } else {
                    ((dm3) d()).s1(new k83(2, null, null, n63Var, null, new p43(Boolean.TRUE, taskCompletionSource), null));
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void z(PendingIntent pendingIntent, TaskCompletionSource taskCompletionSource) {
        if (!r(qi3.zzj)) {
            ((dm3) d()).s1(new k83(2, null, null, null, pendingIntent, new p43(null, taskCompletionSource), null));
            return;
        }
        dm3 dm3Var = (dm3) d();
        a83 a83Var = new a83(3, null, null, pendingIntent, null);
        i53 i53Var = new i53(null, taskCompletionSource);
        Parcel parcelI1 = dm3Var.i1();
        pz2.b(parcelI1, a83Var);
        parcelI1.writeStrongBinder(i53Var);
        dm3Var.l1(parcelI1, 89);
    }
}
