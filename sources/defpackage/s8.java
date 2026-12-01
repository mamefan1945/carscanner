package defpackage;

import android.content.Context;
import android.content.IntentFilter;
import android.location.Location;
import android.location.LocationManager;
import android.os.PowerManager;
import android.util.Log;
import androidx.appcompat.app.e;
import androidx.core.content.PermissionChecker;
import java.util.Calendar;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s8 extends u8 {
    public final /* synthetic */ byte c = 0;
    public final /* synthetic */ e d;
    public final Object e;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public s8(e eVar, Context context) {
        super(eVar);
        this.d = eVar;
        this.e = (PowerManager) context.getApplicationContext().getSystemService("power");
    }

    @Override // defpackage.u8
    public final IntentFilter b() {
        switch (this.c) {
            case 0:
                IntentFilter intentFilter = new IntentFilter();
                intentFilter.addAction("android.os.action.POWER_SAVE_MODE_CHANGED");
                return intentFilter;
            default:
                IntentFilter intentFilter2 = new IntentFilter();
                intentFilter2.addAction("android.intent.action.TIME_SET");
                intentFilter2.addAction("android.intent.action.TIMEZONE_CHANGED");
                intentFilter2.addAction("android.intent.action.TIME_TICK");
                return intentFilter2;
        }
    }

    @Override // defpackage.u8
    public final int c() {
        Location location;
        boolean z;
        long j;
        Location lastKnownLocation;
        byte b = this.c;
        Object obj = this.e;
        switch (b) {
            case 0:
                return n8.a((PowerManager) obj) ? 2 : 1;
            default:
                ao aoVar = (ao) obj;
                LocationManager locationManager = (LocationManager) aoVar.c;
                v52 v52Var = (v52) aoVar.d;
                if (v52Var.b <= System.currentTimeMillis()) {
                    Context context = (Context) aoVar.b;
                    Location lastKnownLocation2 = null;
                    if (PermissionChecker.checkSelfPermission(context, "android.permission.ACCESS_COARSE_LOCATION") == 0) {
                        try {
                            lastKnownLocation = locationManager.isProviderEnabled("network") ? locationManager.getLastKnownLocation("network") : null;
                        } catch (Exception e) {
                            Log.d("TwilightManager", "Failed to get last known location", e);
                        }
                        location = lastKnownLocation;
                    } else {
                        location = null;
                    }
                    if (PermissionChecker.checkSelfPermission(context, "android.permission.ACCESS_FINE_LOCATION") == 0) {
                        try {
                            if (locationManager.isProviderEnabled("gps")) {
                                lastKnownLocation2 = locationManager.getLastKnownLocation("gps");
                            }
                        } catch (Exception e2) {
                            Log.d("TwilightManager", "Failed to get last known location", e2);
                        }
                    }
                    if (lastKnownLocation2 == null || location == null ? lastKnownLocation2 != null : lastKnownLocation2.getTime() > location.getTime()) {
                        location = lastKnownLocation2;
                    }
                    z = false;
                    if (location != null) {
                        long jCurrentTimeMillis = System.currentTimeMillis();
                        u52 u52Var = u52.a;
                        if (u52Var == null) {
                            u52Var = new u52();
                            u52.a = u52Var;
                        }
                        u52 u52Var2 = u52Var;
                        u52Var2.a(location.getLatitude(), location.getLongitude(), jCurrentTimeMillis - t10.MILLIS_IN_DAY);
                        u52Var2.a(location.getLatitude(), location.getLongitude(), jCurrentTimeMillis);
                        z = u52Var2.state == 1;
                        long j2 = u52Var2.sunrise;
                        long j3 = u52Var2.sunset;
                        u52Var2.a(location.getLatitude(), location.getLongitude(), jCurrentTimeMillis + t10.MILLIS_IN_DAY);
                        long j4 = u52Var2.sunrise;
                        if (j2 == -1 || j3 == -1) {
                            j = jCurrentTimeMillis + 43200000;
                        } else {
                            if (jCurrentTimeMillis > j3) {
                                j2 = j4;
                            } else if (jCurrentTimeMillis > j2) {
                                j2 = j3;
                            }
                            j = j2 + t10.MILLIS_IN_MINUTE;
                        }
                        v52Var.a = z;
                        v52Var.b = j;
                    } else {
                        Log.i("TwilightManager", "Could not get last known location. This is probably because the app does not have any location permissions. Falling back to hardcoded sunrise/sunset values.");
                        int i = Calendar.getInstance().get(11);
                        if (i < 6 || i >= 22) {
                            z = true;
                        }
                    }
                    break;
                } else {
                    z = v52Var.a;
                }
                return z ? 2 : 1;
        }
    }

    @Override // defpackage.u8
    public final void d() throws IllegalAccessException {
        byte b = this.c;
        e eVar = this.d;
        switch (b) {
            case 0:
                eVar.f(true, true);
                break;
            default:
                eVar.f(true, true);
                break;
        }
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public s8(e eVar, ao aoVar) {
        super(eVar);
        this.d = eVar;
        this.e = aoVar;
    }
}
