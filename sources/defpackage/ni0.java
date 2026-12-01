package defpackage;

import android.os.IInterface;
import android.util.Log;
import androidx.car.app.HostCall;
import androidx.car.app.HostDispatcher;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class ni0 implements sk1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ HostDispatcher b;
    public final /* synthetic */ String c;
    public final /* synthetic */ String d;
    public final /* synthetic */ HostCall e;

    public /* synthetic */ ni0(HostDispatcher hostDispatcher, String str, String str2, HostCall hostCall, byte b) {
        this.a = b;
        this.b = hostDispatcher;
        this.c = str;
        this.d = str2;
        this.e = hostCall;
    }

    @Override // defpackage.sk1
    public final Object call() {
        byte b = this.a;
        HostCall hostCall = this.e;
        String str = this.d;
        String str2 = this.c;
        HostDispatcher hostDispatcher = this.b;
        switch (b) {
            case 0:
                IInterface iInterfaceA = hostDispatcher.a(str2);
                if (iInterfaceA == null) {
                    Log.e("CarApp.Dispatch", "Could not retrieve host while dispatching call " + str);
                } else {
                    hostCall.dispatch(iInterfaceA);
                }
                return null;
            default:
                IInterface iInterfaceA2 = hostDispatcher.a(str2);
                if (iInterfaceA2 != null) {
                    return hostCall.dispatch(iInterfaceA2);
                }
                Log.e("CarApp.Dispatch", "Could not retrieve host while dispatching call " + str);
                return null;
        }
    }
}
