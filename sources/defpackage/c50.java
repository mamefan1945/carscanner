package defpackage;

import android.app.Activity;
import android.os.Binder;
import androidx.window.area.WindowAreaController;
import androidx.window.area.WindowAreaPresentationSessionCallback;
import androidx.window.area.WindowAreaSessionCallback;
import java.util.concurrent.Executor;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c50 extends WindowAreaController {
    @Override // androidx.window.area.WindowAreaController
    public final Flow getWindowAreaInfos() {
        return new xr(y40.INSTANCE, (byte) 1);
    }

    @Override // androidx.window.area.WindowAreaController
    public final void presentContentOnWindowArea(Binder binder, Activity activity, Executor executor, WindowAreaPresentationSessionCallback windowAreaPresentationSessionCallback) {
        binder.getClass();
        activity.getClass();
        executor.getClass();
        windowAreaPresentationSessionCallback.getClass();
        new IllegalStateException("There are no WindowAreas");
        windowAreaPresentationSessionCallback.b();
    }

    @Override // androidx.window.area.WindowAreaController
    public final void transferActivityToWindowArea(Binder binder, Activity activity, Executor executor, WindowAreaSessionCallback windowAreaSessionCallback) {
        binder.getClass();
        activity.getClass();
        executor.getClass();
        windowAreaSessionCallback.getClass();
        new IllegalStateException("There are no WindowAreas");
        windowAreaSessionCallback.b();
    }
}
