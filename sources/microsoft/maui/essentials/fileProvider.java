package microsoft.maui.essentials;

import androidx.core.content.FileProvider;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class fileProvider extends FileProvider implements IGCUserPeer {
    public static final String __md_methods = "";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Storage.FileProvider, Microsoft.Maui.Essentials", fileProvider.class, "");
    }

    public fileProvider(int i) {
        super(i);
        if (getClass() == fileProvider.class) {
            TypeManager.Activate("Microsoft.Maui.Storage.FileProvider, Microsoft.Maui.Essentials", "System.Int32, System.Private.CoreLib", this, new Object[]{Integer.valueOf(i)});
        }
    }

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

    public fileProvider() {
        if (getClass() == fileProvider.class) {
            TypeManager.Activate("Microsoft.Maui.Storage.FileProvider, Microsoft.Maui.Essentials", "", this, new Object[0]);
        }
    }
}
