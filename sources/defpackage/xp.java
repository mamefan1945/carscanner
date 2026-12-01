package defpackage;

import android.os.Build;
import android.os.Handler;
import android.os.Looper;
import androidx.activity.ComponentActivity;
import androidx.activity.OnBackPressedDispatcher;
import androidx.lifecycle.z;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class xp implements Function0 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ ComponentActivity b;

    public /* synthetic */ xp(ComponentActivity componentActivity, byte b) {
        this.a = b;
        this.b = componentActivity;
    }

    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() {
        byte b = this.a;
        ComponentActivity componentActivity = this.b;
        switch (b) {
            case 0:
                int i = ComponentActivity.a;
                return new z(componentActivity.getApplication(), componentActivity, componentActivity.getIntent() != null ? componentActivity.getIntent().getExtras() : null);
            case 1:
                int i2 = ComponentActivity.a;
                OnBackPressedDispatcher onBackPressedDispatcher = new OnBackPressedDispatcher(new yp(componentActivity, (byte) 0));
                if (Build.VERSION.SDK_INT >= 33) {
                    if (im0.c(Looper.myLooper(), Looper.getMainLooper())) {
                        componentActivity.getLifecycle().addObserver(new zp(onBackPressedDispatcher, componentActivity, (byte) 0));
                    } else {
                        new Handler(Looper.getMainLooper()).post(new e8((Object) componentActivity, (Object) onBackPressedDispatcher, (byte) 4));
                    }
                }
                return onBackPressedDispatcher;
            case 2:
                int i3 = ComponentActivity.a;
                componentActivity.reportFullyDrawn();
                return w82.INSTANCE;
            case 3:
                return ComponentActivity.d(componentActivity);
            default:
                int i4 = ComponentActivity.a;
                ez ezVar = new ez();
                componentActivity.getNavigationEventDispatcher().addInput(ezVar);
                return ezVar;
        }
    }
}
