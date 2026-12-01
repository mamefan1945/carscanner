package defpackage;

import android.util.Log;
import androidx.window.area.WindowAreaPresentationSessionCallback;
import androidx.window.area.a;
import androidx.window.extensions.area.ExtensionWindowAreaPresentation;
import androidx.window.extensions.area.WindowAreaComponent;
import androidx.window.reflection.Consumer2;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class pe2 implements Consumer2 {
    public final Executor a;
    public final WindowAreaPresentationSessionCallback b;
    public final WindowAreaComponent c;
    public int d;
    public final /* synthetic */ a e;

    public pe2(a aVar, Executor executor, WindowAreaPresentationSessionCallback windowAreaPresentationSessionCallback, WindowAreaComponent windowAreaComponent) {
        windowAreaComponent.getClass();
        this.e = aVar;
        this.a = executor;
        this.b = windowAreaPresentationSessionCallback;
        this.c = windowAreaComponent;
    }

    public static final void a(int i, int i2, pe2 pe2Var, a aVar) {
        if (i == 0) {
            aVar.g = false;
            pe2Var.b.b();
            return;
        }
        if (i != 1) {
            if (i == 2) {
                pe2Var.b.c();
                return;
            }
            Log.e(a.i, "Invalid session state value received: " + i);
            return;
        }
        WindowAreaPresentationSessionCallback windowAreaPresentationSessionCallback = pe2Var.b;
        if (i2 == 2) {
            windowAreaPresentationSessionCallback.c();
            return;
        }
        WindowAreaComponent windowAreaComponent = pe2Var.c;
        ExtensionWindowAreaPresentation rearDisplayPresentation = windowAreaComponent.getRearDisplayPresentation();
        rearDisplayPresentation.getClass();
        l80.INSTANCE.getClass();
        new dj1(windowAreaComponent, rearDisplayPresentation, l80.a());
        windowAreaPresentationSessionCallback.a();
    }

    @Override // androidx.window.reflection.Consumer2
    public final void accept(Object obj) {
        final int iIntValue = ((Number) obj).intValue();
        final int i = this.d;
        this.d = iIntValue;
        Executor executor = this.a;
        final a aVar = this.e;
        executor.execute(new Runnable() { // from class: oe2
            @Override // java.lang.Runnable
            public final void run() {
                pe2.a(iIntValue, i, this, aVar);
            }
        });
    }
}
