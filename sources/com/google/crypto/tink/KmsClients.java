package com.google.crypto.tink;

import defpackage.b2;
import java.security.GeneralSecurityException;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Iterator;
import java.util.List;
import java.util.ServiceLoader;
import java.util.concurrent.CopyOnWriteArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class KmsClients {
    public static List a;
    public static final CopyOnWriteArrayList b = new CopyOnWriteArrayList();

    private KmsClients() {
    }

    public static void add(KmsClient kmsClient) {
        b.add(kmsClient);
    }

    public static KmsClient get(String str) throws GeneralSecurityException {
        for (KmsClient kmsClient : b) {
            if (kmsClient.doesSupport(str)) {
                return kmsClient;
            }
        }
        throw new GeneralSecurityException(b2.p("No KMS client does support: ", str));
    }

    @Deprecated
    public static synchronized KmsClient getAutoLoaded(String str) {
        try {
            List<KmsClient> listUnmodifiableList = a;
            if (listUnmodifiableList == null) {
                ArrayList arrayList = new ArrayList();
                Iterator it = ServiceLoader.load(KmsClient.class).iterator();
                while (it.hasNext()) {
                    arrayList.add((KmsClient) it.next());
                }
                listUnmodifiableList = Collections.unmodifiableList(arrayList);
                a = listUnmodifiableList;
            }
            for (KmsClient kmsClient : listUnmodifiableList) {
                if (kmsClient.doesSupport(str)) {
                }
            }
            throw new GeneralSecurityException("No KMS client does support: " + str);
        } catch (Throwable th) {
            throw th;
        }
        return kmsClient;
    }
}
