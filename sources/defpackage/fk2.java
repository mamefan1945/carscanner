package defpackage;

import androidx.core.app.NotificationCompat;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.Scope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class fk2 {
    public static final Api.ClientKey zaa;
    public static final Api.ClientKey zab;
    public static final Api.AbstractClientBuilder zac;
    public static final Scope zae;
    public static final Scope zaf;
    public static final Api zag;
    public static final Api zah;

    static {
        Api.ClientKey clientKey = new Api.ClientKey();
        zaa = clientKey;
        Api.ClientKey clientKey2 = new Api.ClientKey();
        zab = clientKey2;
        cj2 cj2Var = new cj2();
        zac = cj2Var;
        kj2 kj2Var = new kj2();
        zae = new Scope("profile");
        zaf = new Scope(NotificationCompat.CATEGORY_EMAIL);
        zag = new Api("SignIn.API", cj2Var, clientKey);
        zah = new Api("SignIn.INTERNAL_API", kj2Var, clientKey2);
    }
}
