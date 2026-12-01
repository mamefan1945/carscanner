package androidx.car.app;

import android.app.Service;
import android.content.Intent;
import android.os.Bundle;
import android.os.IBinder;
import android.util.Log;
import androidx.car.app.validation.HostValidator;
import defpackage.e8;
import defpackage.h22;
import defpackage.k2;
import defpackage.wm3;
import java.io.FileDescriptor;
import java.io.PrintWriter;
import java.util.HashMap;
import java.util.Iterator;
import java.util.Map;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class CarAppService extends Service {
    private static final String AUTO_DRIVE = "AUTO_DRIVE";
    public static final String CATEGORY_CALLING_APP = "androidx.car.app.category.CALLING";

    @Deprecated
    public static final String CATEGORY_CHARGING_APP = "androidx.car.app.category.CHARGING";
    public static final String CATEGORY_FEATURE_CLUSTER = "androidx.car.app.category.FEATURE_CLUSTER";
    public static final String CATEGORY_IOT_APP = "androidx.car.app.category.IOT";
    public static final String CATEGORY_MESSAGING_APP = "androidx.car.app.category.MESSAGING";
    public static final String CATEGORY_NAVIGATION_APP = "androidx.car.app.category.NAVIGATION";

    @Deprecated
    public static final String CATEGORY_PARKING_APP = "androidx.car.app.category.PARKING";
    public static final String CATEGORY_POI_APP = "androidx.car.app.category.POI";
    public static final String CATEGORY_SETTINGS_APP = "androidx.car.app.category.SETTINGS";
    public static final String CATEGORY_WEATHER_APP = "androidx.car.app.category.WEATHER";
    public static final String SERVICE_INTERFACE = "androidx.car.app.CarAppService";
    private AppInfo mAppInfo;
    private final Map<SessionInfo, CarAppBinder> mBinders = new HashMap();
    private HostInfo mHostInfo;

    public final /* synthetic */ void a() {
        synchronized (this.mBinders) {
            try {
                for (CarAppBinder carAppBinder : this.mBinders.values()) {
                    if (Log.isLoggable("CarApp", 3)) {
                        Log.d("CarApp", "Executing onAutoDriveEnabled for " + carAppBinder.getCurrentSessionInfo());
                    }
                    carAppBinder.onAutoDriveEnabled();
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final /* synthetic */ void b(SessionInfo sessionInfo) {
        synchronized (this.mBinders) {
            try {
                CarAppBinder carAppBinderRemove = this.mBinders.remove(sessionInfo);
                if (carAppBinderRemove != null) {
                    carAppBinderRemove.onDestroyLifecycle();
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public abstract HostValidator createHostValidator();

    @Override // android.app.Service
    public final void dump(FileDescriptor fileDescriptor, PrintWriter printWriter, String[] strArr) {
        super.dump(fileDescriptor, printWriter, strArr);
        if (strArr == null) {
            return;
        }
        for (String str : strArr) {
            if (AUTO_DRIVE.equals(str)) {
                h22.b(new k2(this, (byte) 2));
            }
        }
    }

    public AppInfo getAppInfo() {
        AppInfo appInfo = this.mAppInfo;
        if (appInfo != null) {
            return appInfo;
        }
        AppInfo appInfoCreate = AppInfo.create(this);
        this.mAppInfo = appInfoCreate;
        return appInfoCreate;
    }

    @Deprecated
    public final Session getCurrentSession() {
        synchronized (this.mBinders) {
            try {
                for (Map.Entry<SessionInfo, CarAppBinder> entry : this.mBinders.entrySet()) {
                    if (entry.getKey().getDisplayType() == 0) {
                        return entry.getValue().getCurrentSession();
                    }
                }
                return null;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final HostInfo getHostInfo() {
        return this.mHostInfo;
    }

    public final Session getSession(SessionInfo sessionInfo) {
        synchronized (this.mBinders) {
            try {
                CarAppBinder carAppBinder = this.mBinders.get(sessionInfo);
                if (carAppBinder == null) {
                    return null;
                }
                return carAppBinder.getCurrentSession();
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // android.app.Service
    public final IBinder onBind(Intent intent) {
        CarAppBinder carAppBinder;
        Bundle extras = intent.getExtras();
        SessionInfo sessionInfoE = extras == null ? false : extras.containsKey("androidx.car.app.extra.SESSION_INFO_BUNDLE") ? wm3.e(intent) : SessionInfo.DEFAULT_SESSION_INFO;
        synchronized (this.mBinders) {
            try {
                if (!this.mBinders.containsKey(sessionInfoE)) {
                    this.mBinders.put(sessionInfoE, new CarAppBinder(this, sessionInfoE));
                }
                carAppBinder = this.mBinders.get(sessionInfoE);
                Objects.requireNonNull(carAppBinder);
            } catch (Throwable th) {
                throw th;
            }
        }
        return carAppBinder;
    }

    public Session onCreateSession() {
        throw new RuntimeException("Please override and implement CarAppService#onCreateSession(SessionInfo).");
    }

    @Override // android.app.Service
    public void onDestroy() {
        synchronized (this.mBinders) {
            try {
                Iterator<CarAppBinder> it = this.mBinders.values().iterator();
                while (it.hasNext()) {
                    it.next().destroy();
                }
                this.mBinders.clear();
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // android.app.Service
    public final boolean onUnbind(Intent intent) {
        byte b = 3;
        if (Log.isLoggable("CarApp", 3)) {
            Log.d("CarApp", "onUnbind intent: " + intent);
        }
        Bundle extras = intent.getExtras();
        h22.b(new e8(this, extras == null ? false : extras.containsKey("androidx.car.app.extra.SESSION_INFO_BUNDLE") ? wm3.e(intent) : SessionInfo.DEFAULT_SESSION_INFO, b));
        if (!Log.isLoggable("CarApp", 3)) {
            return true;
        }
        Log.d("CarApp", "onUnbind completed");
        return true;
    }

    public void setAppInfo(AppInfo appInfo) {
        this.mAppInfo = appInfo;
    }

    public void setBinder(SessionInfo sessionInfo, CarAppBinder carAppBinder) {
        Map<SessionInfo, CarAppBinder> map = this.mBinders;
        if (carAppBinder == null) {
            map.remove(sessionInfo);
        } else {
            map.put(sessionInfo, carAppBinder);
        }
    }

    public void setHostInfo(HostInfo hostInfo) {
        this.mHostInfo = hostInfo;
    }

    public Session onCreateSession(SessionInfo sessionInfo) {
        return onCreateSession();
    }
}
