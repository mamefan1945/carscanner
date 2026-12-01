package androidx.car.app.serialization;

import android.os.RemoteException;
import androidx.car.app.IOnDoneCallback;
import androidx.car.app.OnDoneCallback;
import androidx.car.app.utils.f;
import defpackage.im0;
import defpackage.my1;
import defpackage.rk1;
import defpackage.yj;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
public final class ListDelegateImpl<T> implements ListDelegate<T> {
    private int _size;
    private int listHashCode;
    private IRemoteList mStub;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class RemoteListStub<T> extends IRemoteList.Stub {
        private final List<T> mContent;

        /* JADX WARN: Multi-variable type inference failed */
        public RemoteListStub(List<? extends T> list) {
            list.getClass();
            this.mContent = list;
        }

        /* JADX INFO: Access modifiers changed from: private */
        public static final Object requestItemRange$lambda$0(RemoteListStub remoteListStub, int i, int i2) {
            return remoteListStub.mContent.subList(i, i2 + 1);
        }

        @Override // androidx.car.app.serialization.IRemoteList
        public void requestItemRange(final int i, final int i2, IOnDoneCallback iOnDoneCallback) {
            iOnDoneCallback.getClass();
            f.b(iOnDoneCallback, "lazy load content", new rk1() { // from class: androidx.car.app.serialization.a
                @Override // defpackage.rk1
                public final Object a() {
                    return ListDelegateImpl.RemoteListStub.requestItemRange$lambda$0(this.a, i, i2);
                }
            });
        }
    }

    public ListDelegateImpl(List<? extends T> list) {
        list.getClass();
        this._size = -1;
        this.listHashCode = -1;
        this._size = list.size();
        this.listHashCode = list.hashCode();
        this.mStub = new RemoteListStub(list);
    }

    public boolean equals(Object obj) {
        return (obj instanceof ListDelegateImpl) && ((ListDelegateImpl) obj).listHashCode == this.listHashCode;
    }

    @Override // androidx.car.app.serialization.ListDelegate
    public int getSize() {
        return this._size;
    }

    public int hashCode() {
        return this.listHashCode;
    }

    @Override // androidx.car.app.serialization.ListDelegate
    public void requestItemRange(int i, int i2, OnDoneCallback onDoneCallback) {
        onDoneCallback.getClass();
        getSize();
        try {
            IRemoteList iRemoteList = this.mStub;
            if (iRemoteList != null) {
                iRemoteList.requestItemRange(i, i2, f.a(onDoneCallback));
            } else {
                im0.v("mStub");
                throw null;
            }
        } catch (RemoteException e) {
            my1.m(e);
        }
    }

    private ListDelegateImpl() {
        this._size = -1;
        this.listHashCode = -1;
    }
}
