package androidx.car.app;

import android.content.ComponentName;
import android.content.Context;
import android.content.ContextWrapper;
import android.content.Intent;
import android.content.pm.PackageManager;
import android.content.res.Configuration;
import android.content.res.Resources;
import android.hardware.display.DisplayManager;
import android.os.Build;
import android.os.Bundle;
import android.os.IBinder;
import android.util.Log;
import androidx.activity.OnBackPressedDispatcher;
import androidx.car.app.CarContext;
import androidx.car.app.HostDispatcher;
import androidx.car.app.b;
import androidx.car.app.constraints.ConstraintManager;
import androidx.core.content.ContextCompat;
import androidx.lifecycle.Lifecycle;
import defpackage.b2;
import defpackage.c40;
import defpackage.cv0;
import defpackage.dv0;
import defpackage.e1;
import defpackage.h22;
import defpackage.hz1;
import defpackage.jj1;
import defpackage.k2;
import defpackage.mj;
import defpackage.my1;
import defpackage.ny0;
import defpackage.o2;
import defpackage.p5;
import defpackage.rj;
import defpackage.tl1;
import defpackage.vj;
import java.util.Arrays;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class CarContext extends ContextWrapper {
    public static final String ACTION_NAVIGATE = "androidx.car.app.action.NAVIGATE";
    public static final String APP_SERVICE = "app";
    public static final String CAR_SERVICE = "car";
    public static final String CONSTRAINT_SERVICE = "constraints";
    public static final String EXTRA_START_CAR_APP_BINDER_KEY = "androidx.car.app.extra.START_CAR_APP_BINDER_KEY";
    public static final String HARDWARE_SERVICE = "hardware";
    public static final String MEDIA_PLAYBACK_SERVICE = "media_playback";
    public static final String NAVIGATION_SERVICE = "navigation";
    public static final String SCREEN_SERVICE = "screen";
    public static final String SUGGESTION_SERVICE = "suggestion";
    public final OnBackPressedDispatcher a;
    public final HostDispatcher b;
    public final Lifecycle c;
    public final cv0 d;
    public int e;
    public HostInfo f;

    /* JADX INFO: renamed from: androidx.car.app.CarContext$1, reason: invalid class name */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public class AnonymousClass1 extends IOnRequestPermissionsListener.Stub {
        final /* synthetic */ Executor val$executor;
        final /* synthetic */ Lifecycle val$lifecycle;
        final /* synthetic */ OnRequestPermissionsListener val$listener;

        public AnonymousClass1(Lifecycle lifecycle, Executor executor, OnRequestPermissionsListener onRequestPermissionsListener) {
            this.val$lifecycle = lifecycle;
            this.val$executor = executor;
            this.val$listener = onRequestPermissionsListener;
        }

        @Override // androidx.car.app.IOnRequestPermissionsListener
        public void onRequestPermissionsResult(String[] strArr, String[] strArr2) {
            if (this.val$lifecycle.getCurrentState().isAtLeast(Lifecycle.State.CREATED)) {
                this.val$executor.execute(new f(this.val$listener, Arrays.asList(strArr), Arrays.asList(strArr2), (byte) 1));
            }
        }
    }

    public CarContext(final Lifecycle lifecycle, final HostDispatcher hostDispatcher) {
        super(null);
        cv0 cv0Var = new cv0();
        this.d = cv0Var;
        this.e = 0;
        this.f = null;
        this.b = hostDispatcher;
        final byte b = 0;
        cv0Var.a(b.class, "app", new dv0(this) { // from class: sj
            public final /* synthetic */ CarContext b;

            {
                this.b = this;
            }

            @Override // defpackage.dv0
            public final bv0 a() {
                byte b2 = b;
                Lifecycle lifecycle2 = lifecycle;
                HostDispatcher hostDispatcher2 = hostDispatcher;
                CarContext carContext = this.b;
                switch (b2) {
                    case 0:
                        String str = CarContext.APP_SERVICE;
                        Objects.requireNonNull(hostDispatcher2);
                        Objects.requireNonNull(lifecycle2);
                        return new b(carContext, hostDispatcher2, lifecycle2);
                    default:
                        String str2 = CarContext.APP_SERVICE;
                        Objects.requireNonNull(hostDispatcher2);
                        Objects.requireNonNull(lifecycle2);
                        return new androidx.car.app.navigation.b(carContext, hostDispatcher2, lifecycle2);
                }
            }
        });
        final byte b2 = 1;
        cv0Var.a(androidx.car.app.navigation.b.class, "navigation", new dv0(this) { // from class: sj
            public final /* synthetic */ CarContext b;

            {
                this.b = this;
            }

            @Override // defpackage.dv0
            public final bv0 a() {
                byte b3 = b2;
                Lifecycle lifecycle2 = lifecycle;
                HostDispatcher hostDispatcher2 = hostDispatcher;
                CarContext carContext = this.b;
                switch (b3) {
                    case 0:
                        String str = CarContext.APP_SERVICE;
                        Objects.requireNonNull(hostDispatcher2);
                        Objects.requireNonNull(lifecycle2);
                        return new b(carContext, hostDispatcher2, lifecycle2);
                    default:
                        String str2 = CarContext.APP_SERVICE;
                        Objects.requireNonNull(hostDispatcher2);
                        Objects.requireNonNull(lifecycle2);
                        return new androidx.car.app.navigation.b(carContext, hostDispatcher2, lifecycle2);
                }
            }
        });
        cv0Var.a(ScreenManager.class, SCREEN_SERVICE, new rj(this, lifecycle));
        final byte b3 = 0;
        cv0Var.a(ConstraintManager.class, CONSTRAINT_SERVICE, new dv0(this) { // from class: tj
            public final /* synthetic */ CarContext b;

            {
                this.b = this;
            }

            @Override // defpackage.dv0
            public final bv0 a() {
                byte b4 = b3;
                HostDispatcher hostDispatcher2 = hostDispatcher;
                CarContext carContext = this.b;
                switch (b4) {
                    case 0:
                        String str = CarContext.APP_SERVICE;
                        return ConstraintManager.create(carContext, hostDispatcher2);
                    default:
                        String str2 = CarContext.APP_SERVICE;
                        if (carContext.getCarAppApiLevel() < 3) {
                            throw new pi0("Create CarHardwareManager failed", new IllegalArgumentException("Attempted to retrieve CarHardwareManager service, but the host is less than 3"));
                        }
                        try {
                            int i = lj.a;
                            Bundle bundle = carContext.getPackageManager().getServiceInfo(new ComponentName(carContext, (Class<?>) lj.class), 640).metaData;
                            String string = bundle != null ? bundle.getString("androidx.car.app.CarAppMetadataHolderService.CAR_HARDWARE_MANAGER") : null;
                            if (string == null) {
                                throw new ClassNotFoundException("CarHardwareManager metadata could not be found");
                            }
                            if (Class.forName(string).getConstructor(CarContext.class, HostDispatcher.class).newInstance(carContext, hostDispatcher2) == null) {
                                return null;
                            }
                            throw new ClassCastException();
                        } catch (PackageManager.NameNotFoundException | ReflectiveOperationException unused) {
                            my1.k("CarHardwareManager not configured. Did you forget to add a dependency on app-automotive or app-projected artifacts?");
                        }
                        break;
                }
            }
        });
        final byte b4 = 1;
        cv0Var.a(vj.class, HARDWARE_SERVICE, new dv0(this) { // from class: tj
            public final /* synthetic */ CarContext b;

            {
                this.b = this;
            }

            @Override // defpackage.dv0
            public final bv0 a() {
                byte b5 = b4;
                HostDispatcher hostDispatcher2 = hostDispatcher;
                CarContext carContext = this.b;
                switch (b5) {
                    case 0:
                        String str = CarContext.APP_SERVICE;
                        return ConstraintManager.create(carContext, hostDispatcher2);
                    default:
                        String str2 = CarContext.APP_SERVICE;
                        if (carContext.getCarAppApiLevel() < 3) {
                            throw new pi0("Create CarHardwareManager failed", new IllegalArgumentException("Attempted to retrieve CarHardwareManager service, but the host is less than 3"));
                        }
                        try {
                            int i = lj.a;
                            Bundle bundle = carContext.getPackageManager().getServiceInfo(new ComponentName(carContext, (Class<?>) lj.class), 640).metaData;
                            String string = bundle != null ? bundle.getString("androidx.car.app.CarAppMetadataHolderService.CAR_HARDWARE_MANAGER") : null;
                            if (string == null) {
                                throw new ClassNotFoundException("CarHardwareManager metadata could not be found");
                            }
                            if (Class.forName(string).getConstructor(CarContext.class, HostDispatcher.class).newInstance(carContext, hostDispatcher2) == null) {
                                return null;
                            }
                            throw new ClassCastException();
                        } catch (PackageManager.NameNotFoundException | ReflectiveOperationException unused) {
                            my1.k("CarHardwareManager not configured. Did you forget to add a dependency on app-automotive or app-projected artifacts?");
                        }
                        break;
                }
            }
        });
        cv0Var.a(tl1.class, null, new dv0() { // from class: uj
            @Override // defpackage.dv0
            public final bv0 a() {
                CarContext carContext = this.a;
                String str = CarContext.APP_SERVICE;
                try {
                    int i = lj.a;
                    Bundle bundle = carContext.getPackageManager().getServiceInfo(new ComponentName(carContext, (Class<?>) lj.class), 640).metaData;
                    String string = bundle != null ? bundle.getString("androidx.car.app.CarAppMetadataHolderService.RESULT_MANAGER") : null;
                    if (string == null) {
                        throw new ClassNotFoundException("ResultManager metadata could not be found");
                    }
                    if (Class.forName(string).getConstructor(null).newInstance(null) == null) {
                        return null;
                    }
                    throw new ClassCastException();
                } catch (PackageManager.NameNotFoundException | ReflectiveOperationException unused) {
                    my1.k("ResultManager not configured. Did you forget to add a dependency on the app-automotive artifact?");
                    return null;
                }
            }
        });
        cv0Var.a(hz1.class, SUGGESTION_SERVICE, new rj(this, hostDispatcher, lifecycle, (byte) 1));
        cv0Var.a(ny0.class, MEDIA_PLAYBACK_SERVICE, new rj(this, hostDispatcher, lifecycle, (byte) 0));
        this.a = new OnBackPressedDispatcher(new k2(this, (byte) 3));
        this.c = lifecycle;
        lifecycle.addObserver(new c40(hostDispatcher, (byte) 4));
    }

    public static CarContext create(Lifecycle lifecycle) {
        return new CarContext(lifecycle, new HostDispatcher());
    }

    @Deprecated
    public static void startCarApp(Intent intent, Intent intent2) {
        Objects.requireNonNull(intent);
        Objects.requireNonNull(intent2);
        Bundle extras = intent.getExtras();
        IBinder binder = extras != null ? extras.getBinder(EXTRA_START_CAR_APP_BINDER_KEY) : null;
        if (binder == null) {
            jj1.h("Notification intent missing expected extra");
            return;
        }
        IStartCarApp iStartCarAppAsInterface = IStartCarApp.Stub.asInterface(binder);
        Objects.requireNonNull(iStartCarAppAsInterface);
        androidx.car.app.utils.f.d("startCarApp from notification", new mj(iStartCarAppAsInterface, intent2, (byte) 1));
    }

    public final void a(Context context, Configuration configuration) {
        h22.a();
        if (getBaseContext() == null) {
            Object systemService = context.getSystemService("display");
            Objects.requireNonNull(systemService);
            attachBaseContext(context.createDisplayContext(((DisplayManager) systemService).createVirtualDisplay("CarAppService", configuration.screenWidthDp, configuration.screenHeightDp, configuration.densityDpi, null, 8).getDisplay()).createConfigurationContext(configuration));
        }
        b(configuration);
    }

    public final void b(Configuration configuration) {
        h22.a();
        if (Log.isLoggable("CarApp", 3)) {
            Log.d("CarApp", "Car configuration changed, configuration: " + configuration + ", displayMetrics: " + getResources().getDisplayMetrics());
        }
        Resources resources = getResources();
        Objects.requireNonNull(configuration);
        resources.updateConfiguration(configuration, getResources().getDisplayMetrics());
    }

    public void finishCarApp() {
        this.b.dispatch(CAR_SERVICE, "finish", new p5((byte) 16));
    }

    public ComponentName getCallingComponent() {
        try {
            if (getCarService(tl1.class) == null) {
                throw null;
            }
            throw new ClassCastException();
        } catch (IllegalStateException unused) {
            return null;
        }
    }

    public int getCarAppApiLevel() {
        int i = this.e;
        if (i != 0) {
            return i;
        }
        my1.k("Car App API level hasn't been established yet");
        return 0;
    }

    public Object getCarService(String str) {
        Objects.requireNonNull(str);
        cv0 cv0Var = this.d;
        Class cls = (Class) cv0Var.d.get(str);
        if (cls != null) {
            return cv0Var.b(cls);
        }
        jj1.h(b2.q("The name '", str, "' does not correspond to a car service"));
        return null;
    }

    public String getCarServiceName(Class<?> cls) {
        Objects.requireNonNull(cls);
        String str = (String) this.d.e.get(cls);
        if (str != null) {
            return str;
        }
        jj1.h("The class does not correspond to a car service");
        return null;
    }

    public HostInfo getHostInfo() {
        return this.f;
    }

    public OnBackPressedDispatcher getOnBackPressedDispatcher() {
        return this.a;
    }

    public boolean isDarkMode() {
        return (getResources().getConfiguration().uiMode & 48) == 32;
    }

    public void requestPermissions(List<String> list, Executor executor, OnRequestPermissionsListener onRequestPermissionsListener) {
        Objects.requireNonNull(executor);
        Objects.requireNonNull(list);
        Objects.requireNonNull(onRequestPermissionsListener);
        ComponentName componentName = new ComponentName(this, (Class<?>) CarAppPermissionActivity.class);
        Bundle bundle = new Bundle(2);
        bundle.putBinder("androidx.car.app.action.EXTRA_ON_REQUEST_PERMISSIONS_RESULT_LISTENER_KEY", new AnonymousClass1(this.c, executor, onRequestPermissionsListener).asBinder());
        bundle.putStringArray("androidx.car.app.action.EXTRA_PERMISSIONS_KEY", (String[]) list.toArray(new String[0]));
        startActivity(new Intent("androidx.car.app.action.REQUEST_PERMISSIONS").setComponent(componentName).putExtras(bundle).addFlags(268435456), Build.VERSION.SDK_INT >= 26 ? e1.K() : null);
    }

    public void setCarAppResult(int i, Intent intent) {
        getCarService(tl1.class).getClass();
        throw new ClassCastException();
    }

    public void setCarHost(ICarHost iCarHost) {
        h22.a();
        Objects.requireNonNull(iCarHost);
        this.b.setCarHost(iCarHost);
    }

    public void updateHandshakeInfo(HandshakeInfo handshakeInfo) {
        this.e = handshakeInfo.getHostCarAppApiLevel();
    }

    public <T> T getCarService(Class<T> cls) {
        Objects.requireNonNull(cls);
        return (T) this.d.b(cls);
    }

    public void startCarApp(Intent intent) {
        Objects.requireNonNull(intent);
        this.b.dispatch(CAR_SERVICE, "startCarApp", new o2(intent, (byte) 3));
    }

    public void requestPermissions(List<String> list, OnRequestPermissionsListener onRequestPermissionsListener) {
        requestPermissions(list, ContextCompat.getMainExecutor(this), onRequestPermissionsListener);
    }
}
