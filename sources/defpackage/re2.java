package defpackage;

import android.util.Log;
import androidx.window.area.WindowAreaSessionCallback;
import androidx.window.area.a;
import androidx.window.extensions.area.WindowAreaComponent;
import androidx.window.reflection.Consumer2;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class re2 implements Consumer2 {
    public final Executor a;
    public final WindowAreaSessionCallback b;
    public final WindowAreaComponent c;
    public final /* synthetic */ a d;

    public re2(a aVar, Executor executor, WindowAreaSessionCallback windowAreaSessionCallback, WindowAreaComponent windowAreaComponent) {
        windowAreaComponent.getClass();
        this.d = aVar;
        this.a = executor;
        this.b = windowAreaSessionCallback;
        this.c = windowAreaComponent;
    }

    @Override // androidx.window.reflection.Consumer2
    public final void accept(Object obj) {
        int iIntValue = ((Number) obj).intValue();
        if (iIntValue == 0) {
            this.d.f = false;
            this.a.execute(new qe2(this));
            return;
        }
        if (iIntValue == 1) {
            this.a.execute(new qe2(this, new qc(this.c)));
            return;
        }
        nh.INSTANCE.getClass();
        if (nh.a == pa2.STRICT) {
            Log.d(a.i, "Received an unknown session status value: " + iIntValue);
        }
        this.d.f = false;
        this.a.execute(new qe2(this));
    }
}
