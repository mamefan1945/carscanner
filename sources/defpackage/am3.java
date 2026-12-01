package defpackage;

import java.io.IOException;
import java.net.HttpURLConnection;
import java.net.URI;
import java.net.URISyntaxException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class am3 {
    public final nl3 a(String str) {
        nl3 nl3Var = nl3.zzb;
        try {
            li3.b("Pinging URL: " + str);
            HttpURLConnection httpURLConnection = (HttpURLConnection) new URI(str).toURL().openConnection();
            try {
                ea3 ea3Var = is2.e.a;
                httpURLConnection.setConnectTimeout(60000);
                httpURLConnection.setInstanceFollowRedirects(true);
                httpURLConnection.setReadTimeout(60000);
                httpURLConnection.setUseCaches(false);
                new pg3();
                synchronized (pg3.a) {
                }
                int responseCode = httpURLConnection.getResponseCode();
                pg3.a();
                if (responseCode < 200 || responseCode >= 300) {
                    li3.e("Received non-success response code " + responseCode + " from pinging URL: " + str);
                    if (responseCode == 502) {
                        nl3Var = nl3.zzc;
                    }
                } else {
                    nl3Var = nl3.zza;
                }
                httpURLConnection.disconnect();
                return nl3Var;
            } catch (Throwable th) {
                httpURLConnection.disconnect();
                throw th;
            }
        } catch (IOException e) {
            e = e;
            li3.e("Error while pinging URL: " + str + ". " + e.getMessage());
            return nl3.zzc;
        } catch (IndexOutOfBoundsException e2) {
            e = e2;
            li3.e("Error while parsing ping URL: " + str + ". " + e.getMessage());
            return nl3Var;
        } catch (RuntimeException e3) {
            e = e3;
            li3.e("Error while pinging URL: " + str + ". " + e.getMessage());
            return nl3.zzc;
        } catch (URISyntaxException e4) {
            e = e4;
            li3.e("Error while parsing ping URL: " + str + ". " + e.getMessage());
            return nl3Var;
        }
    }
}
