package androidx.car.app.notification;

import android.content.BroadcastReceiver;
import android.content.ComponentName;
import android.content.Context;
import android.content.Intent;
import android.os.Bundle;
import android.os.IBinder;
import android.util.Log;
import androidx.car.app.CarContext;
import androidx.car.app.IStartCarApp;
import androidx.car.app.utils.f;
import defpackage.mj;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class CarAppNotificationBroadcastReceiver extends BroadcastReceiver {
    public static final /* synthetic */ int a = 0;

    @Override // android.content.BroadcastReceiver
    public final void onReceive(Context context, Intent intent) {
        IBinder binder;
        ComponentName componentName = (ComponentName) intent.getParcelableExtra("androidx.car.app.notification.COMPONENT_EXTRA_KEY");
        intent.removeExtra("androidx.car.app.notification.COMPONENT_EXTRA_KEY");
        intent.setComponent(componentName);
        Bundle extras = intent.getExtras();
        if (extras != null) {
            binder = extras.getBinder(CarContext.EXTRA_START_CAR_APP_BINDER_KEY);
            extras.remove(CarContext.EXTRA_START_CAR_APP_BINDER_KEY);
        } else {
            binder = null;
        }
        if (binder == null) {
            Log.e("CarApp.NBR", "Notification intent missing expected extra: " + intent);
        } else {
            IStartCarApp iStartCarAppAsInterface = IStartCarApp.Stub.asInterface(binder);
            Objects.requireNonNull(iStartCarAppAsInterface);
            f.d("startCarApp from notification", new mj(iStartCarAppAsInterface, intent, (byte) 0));
        }
    }
}
