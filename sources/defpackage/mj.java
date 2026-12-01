package defpackage;

import android.content.Intent;
import androidx.car.app.CarContext;
import androidx.car.app.IStartCarApp;
import androidx.car.app.notification.CarAppNotificationBroadcastReceiver;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class mj implements sk1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ IStartCarApp b;
    public final /* synthetic */ Intent c;

    public /* synthetic */ mj(IStartCarApp iStartCarApp, Intent intent, byte b) {
        this.a = b;
        this.b = iStartCarApp;
        this.c = intent;
    }

    @Override // defpackage.sk1
    public final Object call() {
        byte b = this.a;
        Intent intent = this.c;
        IStartCarApp iStartCarApp = this.b;
        switch (b) {
            case 0:
                int i = CarAppNotificationBroadcastReceiver.a;
                iStartCarApp.startCarApp(intent);
                break;
            default:
                String str = CarContext.APP_SERVICE;
                iStartCarApp.startCarApp(intent);
                break;
        }
        return null;
    }
}
