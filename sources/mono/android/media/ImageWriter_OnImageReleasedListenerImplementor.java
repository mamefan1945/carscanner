package mono.android.media;

import android.media.ImageWriter;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class ImageWriter_OnImageReleasedListenerImplementor implements IGCUserPeer, ImageWriter.OnImageReleasedListener {
    public static final String __md_methods = "n_onImageReleased:(Landroid/media/ImageWriter;)V:GetOnImageReleased_Landroid_media_ImageWriter_Handler:Android.Media.ImageWriter+IOnImageReleasedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.ImageWriter+IOnImageReleasedListenerImplementor, Mono.Android", ImageWriter_OnImageReleasedListenerImplementor.class, __md_methods);
    }

    public ImageWriter_OnImageReleasedListenerImplementor() {
        if (getClass() == ImageWriter_OnImageReleasedListenerImplementor.class) {
            TypeManager.Activate("Android.Media.ImageWriter+IOnImageReleasedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onImageReleased(ImageWriter imageWriter);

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

    @Override // android.media.ImageWriter.OnImageReleasedListener
    public void onImageReleased(ImageWriter imageWriter) {
        n_onImageReleased(imageWriter);
    }
}
