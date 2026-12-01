package defpackage;

import android.app.Activity;
import android.content.Intent;
import androidx.fragment.app.Fragment;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lk2 extends sk2 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Intent b;
    public final /* synthetic */ int c;
    public final /* synthetic */ Object d;

    public /* synthetic */ lk2(Intent intent, Object obj, int i, byte b) {
        this.a = b;
        this.b = intent;
        this.d = obj;
        this.c = i;
    }

    @Override // defpackage.sk2
    public final void a() {
        byte b = this.a;
        int i = this.c;
        Object obj = this.d;
        Intent intent = this.b;
        switch (b) {
            case 0:
                if (intent != null) {
                    ((Activity) obj).startActivityForResult(intent, i);
                }
                break;
            default:
                if (intent != null) {
                    ((Fragment) obj).startActivityForResult(intent, i);
                }
                break;
        }
    }
}
