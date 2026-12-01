package com.google.android.gms.common.api.internal;

import android.app.PendingIntent;
import android.os.DeadObjectException;
import android.os.RemoteException;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApiClient;
import com.google.android.gms.common.api.Result;
import com.google.android.gms.common.api.Status;
import defpackage.e03;
import defpackage.oe;
import defpackage.re;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class BaseImplementation {

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class ApiMethodImpl<R extends Result, A extends Api.AnyClient> extends BasePendingResult<R> implements oe {
        public final Api.AnyClientKey o;
        public final Api p;

        /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
        public ApiMethodImpl(Api<?> api, GoogleApiClient googleApiClient) {
            super(googleApiClient);
            e03.h(googleApiClient, "GoogleApiClient must not be null");
            e03.h(api, "Api must not be null");
            this.o = api.zac();
            this.p = api;
        }

        public abstract void doExecute(A a);

        public final Api<?> getApi() {
            return this.p;
        }

        public final Api.AnyClientKey<A> getClientKey() {
            return this.o;
        }

        public final void run(A a) throws DeadObjectException {
            try {
                doExecute(a);
            } catch (DeadObjectException e) {
                setFailedResult(e);
                throw e;
            } catch (RemoteException e2) {
                setFailedResult(e2);
            }
        }

        @Override // defpackage.oe
        public final void setFailedResult(Status status) {
            e03.b(!status.isSuccess(), "Failed result must not be success");
            R rCreateFailedResult = createFailedResult(status);
            a(rCreateFailedResult);
            onSetFailedResult(rCreateFailedResult);
        }

        /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
        @Deprecated
        public ApiMethodImpl(Api.AnyClientKey<A> anyClientKey, GoogleApiClient googleApiClient) {
            super(googleApiClient);
            e03.h(googleApiClient, "GoogleApiClient must not be null");
            e03.g(anyClientKey);
            this.o = anyClientKey;
            this.p = null;
        }

        private void setFailedResult(RemoteException remoteException) {
            setFailedResult(new Status(8, remoteException.getLocalizedMessage(), (PendingIntent) null));
        }

        public void onSetFailedResult(R r) {
        }

        public ApiMethodImpl(re reVar) {
            super(reVar);
            this.o = new Api.AnyClientKey();
            this.p = null;
        }
    }
}
