package defpackage;

import android.text.TextUtils;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.api.internal.ApiKey;
import java.util.ArrayList;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ud extends Exception {
    public final /* synthetic */ byte a;
    public final Object b;

    public /* synthetic */ ud(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // java.lang.Throwable
    public final String getMessage() {
        switch (this.a) {
            case 0:
                ArrayList arrayList = new ArrayList();
                ib ibVar = (ib) this.b;
                Iterator it = ((fb) ibVar.keySet()).iterator();
                boolean z = true;
                while (true) {
                    eb ebVar = (eb) it;
                    if (!ebVar.hasNext()) {
                        StringBuilder sb = new StringBuilder();
                        if (z) {
                            sb.append("None of the queried APIs are available. ");
                        } else {
                            sb.append("Some of the queried APIs are unavailable. ");
                        }
                        sb.append(TextUtils.join("; ", arrayList));
                        return sb.toString();
                    }
                    ApiKey apiKey = (ApiKey) ebVar.next();
                    ConnectionResult connectionResult = (ConnectionResult) ibVar.get(apiKey);
                    e03.g(connectionResult);
                    z &= !connectionResult.isSuccess();
                    String strZaa = apiKey.zaa();
                    String strValueOf = String.valueOf(connectionResult);
                    StringBuilder sb2 = new StringBuilder(String.valueOf(strZaa).length() + 2 + strValueOf.length());
                    sb2.append(strZaa);
                    sb2.append(": ");
                    sb2.append(strValueOf);
                    arrayList.add(sb2.toString());
                }
                break;
            default:
                return toString();
        }
    }

    @Override // java.lang.Throwable
    public String toString() {
        switch (this.a) {
            case 1:
                return "IncorrectConstraintException: " + ((ArrayList) this.b).toString();
            default:
                return super.toString();
        }
    }
}
