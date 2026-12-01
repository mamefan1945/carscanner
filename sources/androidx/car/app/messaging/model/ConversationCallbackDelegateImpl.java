package androidx.car.app.messaging.model;

import android.os.RemoteException;
import androidx.car.app.IOnDoneCallback;
import androidx.car.app.OnDoneCallback;
import androidx.car.app.utils.f;
import defpackage.my1;
import defpackage.rk1;
import defpackage.ts;
import defpackage.us;
import defpackage.yj;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
class ConversationCallbackDelegateImpl implements us {
    private final IConversationCallback mConversationCallbackBinder;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @yj
    public static class ConversationCallbackStub extends IConversationCallback.Stub {
        private final ts mConversationCallback;

        public ConversationCallbackStub(ts tsVar) {
            this.mConversationCallback = tsVar;
        }

        /* JADX INFO: Access modifiers changed from: private */
        public /* synthetic */ Object lambda$onMarkAsRead$0() {
            this.mConversationCallback.getClass();
            return null;
        }

        /* JADX INFO: Access modifiers changed from: private */
        public /* synthetic */ Object lambda$onTextReply$1(String str) {
            this.mConversationCallback.getClass();
            return null;
        }

        @Override // androidx.car.app.messaging.model.IConversationCallback
        public void onMarkAsRead(IOnDoneCallback iOnDoneCallback) {
            f.b(iOnDoneCallback, "onMarkAsRead", new rk1() { // from class: androidx.car.app.messaging.model.b
                @Override // defpackage.rk1
                public final Object a() {
                    return this.a.lambda$onMarkAsRead$0();
                }
            });
        }

        @Override // androidx.car.app.messaging.model.IConversationCallback
        public void onTextReply(IOnDoneCallback iOnDoneCallback, final String str) {
            f.b(iOnDoneCallback, "onReply", new rk1() { // from class: androidx.car.app.messaging.model.a
                @Override // defpackage.rk1
                public final Object a() {
                    return this.a.lambda$onTextReply$1(str);
                }
            });
        }
    }

    public ConversationCallbackDelegateImpl(ts tsVar) {
        this.mConversationCallbackBinder = new ConversationCallbackStub(tsVar);
    }

    public void sendMarkAsRead(OnDoneCallback onDoneCallback) {
        try {
            IConversationCallback iConversationCallback = this.mConversationCallbackBinder;
            Objects.requireNonNull(iConversationCallback);
            iConversationCallback.onMarkAsRead(f.a(onDoneCallback));
        } catch (RemoteException e) {
            my1.m(e);
        }
    }

    public void sendTextReply(String str, OnDoneCallback onDoneCallback) {
        try {
            IConversationCallback iConversationCallback = this.mConversationCallbackBinder;
            Objects.requireNonNull(iConversationCallback);
            iConversationCallback.onTextReply(f.a(onDoneCallback), str);
        } catch (RemoteException e) {
            my1.m(e);
        }
    }

    private ConversationCallbackDelegateImpl() {
        this.mConversationCallbackBinder = null;
    }
}
