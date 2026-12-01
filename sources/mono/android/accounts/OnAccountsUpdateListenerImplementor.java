package mono.android.accounts;

import android.accounts.Account;
import android.accounts.OnAccountsUpdateListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class OnAccountsUpdateListenerImplementor implements IGCUserPeer, OnAccountsUpdateListener {
    public static final String __md_methods = "n_onAccountsUpdated:([Landroid/accounts/Account;)V:GetOnAccountsUpdated_arrayLandroid_accounts_Account_Handler:Android.Accounts.IOnAccountsUpdateListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Accounts.IOnAccountsUpdateListenerImplementor, Mono.Android", OnAccountsUpdateListenerImplementor.class, __md_methods);
    }

    public OnAccountsUpdateListenerImplementor() {
        if (getClass() == OnAccountsUpdateListenerImplementor.class) {
            TypeManager.Activate("Android.Accounts.IOnAccountsUpdateListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onAccountsUpdated(Account[] accountArr);

    @Override // mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // mono.android.IGCUserPeer
    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    @Override // android.accounts.OnAccountsUpdateListener
    public void onAccountsUpdated(Account[] accountArr) {
        n_onAccountsUpdated(accountArr);
    }
}
