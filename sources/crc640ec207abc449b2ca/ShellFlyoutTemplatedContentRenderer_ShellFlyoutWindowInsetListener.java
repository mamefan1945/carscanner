package crc640ec207abc449b2ca;

import crc6452ffdc5b34af3a0f.MauiWindowInsetListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class ShellFlyoutTemplatedContentRenderer_ShellFlyoutWindowInsetListener extends MauiWindowInsetListener implements IGCUserPeer {
    public static final String __md_methods = "";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Controls.Platform.Compatibility.ShellFlyoutTemplatedContentRenderer+ShellFlyoutWindowInsetListener, Microsoft.Maui.Controls", ShellFlyoutTemplatedContentRenderer_ShellFlyoutWindowInsetListener.class, "");
    }

    public ShellFlyoutTemplatedContentRenderer_ShellFlyoutWindowInsetListener(int i) {
        super(i);
        if (getClass() == ShellFlyoutTemplatedContentRenderer_ShellFlyoutWindowInsetListener.class) {
            TypeManager.Activate("Microsoft.Maui.Controls.Platform.Compatibility.ShellFlyoutTemplatedContentRenderer+ShellFlyoutWindowInsetListener, Microsoft.Maui.Controls", "System.Int32, System.Private.CoreLib", this, new Object[]{Integer.valueOf(i)});
        }
    }

    @Override // crc6452ffdc5b34af3a0f.MauiWindowInsetListener, mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // crc6452ffdc5b34af3a0f.MauiWindowInsetListener, mono.android.IGCUserPeer
    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }
}
