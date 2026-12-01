package defpackage;

import androidx.activity.ComponentActivity;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class yp implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ ComponentActivity b;

    public /* synthetic */ yp(ComponentActivity componentActivity, byte b) {
        this.a = b;
        this.b = componentActivity;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        ComponentActivity componentActivity = this.b;
        switch (b) {
            case 0:
                ComponentActivity.e(componentActivity);
                break;
            default:
                int i = ComponentActivity.a;
                componentActivity.invalidateMenu();
                break;
        }
    }
}
