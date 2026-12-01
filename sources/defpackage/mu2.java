package defpackage;

import android.app.PendingIntent;
import android.content.Context;
import android.location.Location;
import android.os.Looper;
import android.os.WorkSource;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApi;
import com.google.android.gms.common.api.internal.ListenerHolder;
import com.google.android.gms.common.api.internal.RegistrationMethods;
import com.google.android.gms.common.api.internal.TaskApiCall;
import com.google.android.gms.common.api.internal.a;
import com.google.android.gms.location.CurrentLocationRequest;
import com.google.android.gms.location.DeviceOrientationListener;
import com.google.android.gms.location.DeviceOrientationRequest;
import com.google.android.gms.location.FusedLocationProviderClient;
import com.google.android.gms.location.LastLocationRequest;
import com.google.android.gms.location.LocationCallback;
import com.google.android.gms.location.LocationListener;
import com.google.android.gms.location.LocationRequest;
import com.google.android.gms.tasks.CancellationToken;
import com.google.android.gms.tasks.Task;
import com.google.android.gms.tasks.TaskCompletionSource;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mu2 extends GoogleApi implements FusedLocationProviderClient {
    public static final Api.ClientKey k;
    public static final Object l;
    public static Object m;
    public static final Api zzb;

    static {
        Api.ClientKey clientKey = new Api.ClientKey();
        k = clientKey;
        zzb = new Api("LocationServices.API", new nt2(), clientKey);
        l = new Object();
    }

    public final Task b(LocationRequest locationRequest, ListenerHolder listenerHolder) {
        gu2 gu2Var = new gu2(this, listenerHolder, gy2.f);
        return doRegisterEventListener(RegistrationMethods.builder().register(new sx2(gu2Var, locationRequest, (byte) 0)).unregister(gu2Var).withHolder(listenerHolder).setMethodKey(2435).build());
    }

    public final Task c(LocationRequest locationRequest, ListenerHolder listenerHolder) {
        gu2 gu2Var = new gu2(this, listenerHolder, gy2.d);
        return doRegisterEventListener(RegistrationMethods.builder().register(new sx2(gu2Var, locationRequest, (byte) 1)).unregister(gu2Var).withHolder(listenerHolder).setMethodKey(2436).build());
    }

    public final Task d(DeviceOrientationRequest deviceOrientationRequest, ListenerHolder listenerHolder) {
        gv2 gv2Var = new gv2(listenerHolder, deviceOrientationRequest, (byte) 0);
        return doRegisterEventListener(RegistrationMethods.builder().register(gv2Var).unregister(new yq2(listenerHolder, (byte) 1)).withHolder(listenerHolder).setMethodKey(2434).build());
    }

    @Override // com.google.android.gms.location.FusedLocationProviderClient
    public final Task flushLocations() {
        return doWrite(TaskApiCall.builder().run(wx2.c).setMethodKey(2422).build());
    }

    @Override // com.google.android.gms.common.api.GoogleApi
    public final String getApiFallbackAttributionTag(Context context) {
        return null;
    }

    @Override // com.google.android.gms.location.FusedLocationProviderClient
    public final Task getCurrentLocation(int i, CancellationToken cancellationToken) {
        px2.y(i);
        CurrentLocationRequest currentLocationRequest = new CurrentLocationRequest(10000L, 0, i, hu0.MAX_VALUE, false, 0, new WorkSource(null), null);
        if (cancellationToken != null) {
            e03.b(!cancellationToken.isCancellationRequested(), "cancellationToken may not be already canceled");
        }
        Task taskDoRead = doRead(TaskApiCall.builder().run(new g9((Object) currentLocationRequest, (Object) cancellationToken, (byte) 27)).setMethodKey(2415).build());
        if (cancellationToken == null) {
            return taskDoRead;
        }
        TaskCompletionSource taskCompletionSource = new TaskCompletionSource(cancellationToken);
        taskDoRead.continueWith(new lw2(taskCompletionSource));
        return taskCompletionSource.getTask();
    }

    @Override // com.google.android.gms.location.FusedLocationProviderClient
    public final Task getLastLocation(LastLocationRequest lastLocationRequest) {
        return doRead(TaskApiCall.builder().run(new k11(lastLocationRequest, (byte) 27)).setMethodKey(2414).setFeatures(qi3.zzf).build());
    }

    @Override // com.google.android.gms.location.FusedLocationProviderClient
    public final Task getLocationAvailability() {
        return doRead(TaskApiCall.builder().run(rc.c).setMethodKey(2416).build());
    }

    @Override // com.google.android.gms.location.FusedLocationProviderClient
    public final Task removeDeviceOrientationUpdates(DeviceOrientationListener deviceOrientationListener) {
        return doUnregisterEventListener(a.c(deviceOrientationListener, "DeviceOrientationListener"), 2440).continueWith(g8.d, qc.d);
    }

    @Override // com.google.android.gms.location.FusedLocationProviderClient
    public final Task removeLocationUpdates(PendingIntent pendingIntent) {
        return doWrite(TaskApiCall.builder().run(new az2(pendingIntent, (byte) 0)).setMethodKey(2418).build());
    }

    @Override // com.google.android.gms.location.FusedLocationProviderClient
    public final Task requestDeviceOrientationUpdates(DeviceOrientationRequest deviceOrientationRequest, DeviceOrientationListener deviceOrientationListener, Looper looper) {
        if (looper == null) {
            looper = Looper.myLooper();
            e03.h(looper, "invalid null looper");
        }
        return d(deviceOrientationRequest, a.a(looper, deviceOrientationListener, "DeviceOrientationListener"));
    }

    @Override // com.google.android.gms.location.FusedLocationProviderClient
    public final Task requestLocationUpdates(LocationRequest locationRequest, PendingIntent pendingIntent) {
        return doWrite(TaskApiCall.builder().run(new g9((Object) pendingIntent, (Object) locationRequest, (byte) 28)).setMethodKey(2417).build());
    }

    @Override // com.google.android.gms.location.FusedLocationProviderClient
    public final Task setMockLocation(Location location) {
        if (location != null) {
            return doWrite(TaskApiCall.builder().run(new k11(location, (byte) 28)).setMethodKey(2421).build());
        }
        p5.g();
        return null;
    }

    @Override // com.google.android.gms.location.FusedLocationProviderClient
    public final Task setMockMode(boolean z) {
        synchronized (l) {
            try {
                if (!z) {
                    Object obj = m;
                    if (obj != null) {
                        m = null;
                        return doUnregisterEventListener(a.c(obj, "Object"), 2420).continueWith(g8.c, qc.c);
                    }
                } else if (m == null) {
                    Object obj2 = new Object();
                    m = obj2;
                    return doRegisterEventListener(RegistrationMethods.builder().register(gy2.e).unregister(wx2.d).withHolder(a.a(Looper.getMainLooper(), obj2, "Object")).setMethodKey(2420).build());
                }
                rm3 rm3Var = new rm3();
                rm3Var.a(null);
                return rm3Var;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // com.google.android.gms.location.FusedLocationProviderClient
    public final Task requestDeviceOrientationUpdates(DeviceOrientationRequest deviceOrientationRequest, Executor executor, DeviceOrientationListener deviceOrientationListener) {
        return d(deviceOrientationRequest, a.b(deviceOrientationListener, "DeviceOrientationListener", executor));
    }

    @Override // com.google.android.gms.location.FusedLocationProviderClient
    public final Task removeLocationUpdates(LocationCallback locationCallback) {
        return doUnregisterEventListener(a.c(locationCallback, "LocationCallback"), 2418).continueWith(g8.b, gy2.c);
    }

    @Override // com.google.android.gms.location.FusedLocationProviderClient
    public final Task requestLocationUpdates(LocationRequest locationRequest, LocationCallback locationCallback, Looper looper) {
        if (looper == null) {
            looper = Looper.myLooper();
            e03.h(looper, "invalid null looper");
        }
        return c(locationRequest, a.a(looper, locationCallback, "LocationCallback"));
    }

    @Override // com.google.android.gms.location.FusedLocationProviderClient
    public final Task removeLocationUpdates(LocationListener locationListener) {
        return doUnregisterEventListener(a.c(locationListener, "LocationListener"), 2418).continueWith(g8.e, gy2.b);
    }

    @Override // com.google.android.gms.location.FusedLocationProviderClient
    public final Task requestLocationUpdates(LocationRequest locationRequest, LocationListener locationListener, Looper looper) {
        if (looper == null) {
            looper = Looper.myLooper();
            e03.h(looper, "invalid null looper");
        }
        return b(locationRequest, a.a(looper, locationListener, "LocationListener"));
    }

    @Override // com.google.android.gms.location.FusedLocationProviderClient
    public final Task requestLocationUpdates(LocationRequest locationRequest, Executor executor, LocationCallback locationCallback) {
        return c(locationRequest, a.b(locationCallback, "LocationCallback", executor));
    }

    @Override // com.google.android.gms.location.FusedLocationProviderClient
    public final Task getLastLocation() {
        return doRead(TaskApiCall.builder().run(wx2.b).setMethodKey(2414).build());
    }

    @Override // com.google.android.gms.location.FusedLocationProviderClient
    public final Task requestLocationUpdates(LocationRequest locationRequest, Executor executor, LocationListener locationListener) {
        return b(locationRequest, a.b(locationListener, "LocationListener", executor));
    }

    @Override // com.google.android.gms.location.FusedLocationProviderClient
    public final Task getCurrentLocation(CurrentLocationRequest currentLocationRequest, CancellationToken cancellationToken) {
        if (cancellationToken != null) {
            e03.b(!cancellationToken.isCancellationRequested(), "cancellationToken may not be already canceled");
        }
        Task taskDoRead = doRead(TaskApiCall.builder().run(new g9((Object) currentLocationRequest, (Object) cancellationToken, (byte) 27)).setMethodKey(2415).build());
        if (cancellationToken == null) {
            return taskDoRead;
        }
        TaskCompletionSource taskCompletionSource = new TaskCompletionSource(cancellationToken);
        taskDoRead.continueWith(new lw2(taskCompletionSource));
        return taskCompletionSource.getTask();
    }
}
