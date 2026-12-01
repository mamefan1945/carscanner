package crc648e35430423bd4943;

import java.io.Writer;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class GLTextureView_LogWriter extends Writer implements IGCUserPeer {
    public static final String __md_methods = "n_close:()V:GetCloseHandler\nn_flush:()V:GetFlushHandler\nn_write:([CII)V:GetWrite_arrayCIIHandler\n";
    private ArrayList refList;

    static {
        Runtime.register("SkiaSharp.Views.Android.GLTextureView+LogWriter, SkiaSharp.Views.Android", GLTextureView_LogWriter.class, __md_methods);
    }

    public GLTextureView_LogWriter() {
        if (getClass() == GLTextureView_LogWriter.class) {
            TypeManager.Activate("SkiaSharp.Views.Android.GLTextureView+LogWriter, SkiaSharp.Views.Android", "", this, new Object[0]);
        }
    }

    private native void n_close();

    private native void n_flush();

    private native void n_write(char[] cArr, int i, int i2);

    @Override // java.io.Writer, java.io.Closeable, java.lang.AutoCloseable
    public void close() {
        n_close();
    }

    @Override // java.io.Writer, java.io.Flushable
    public void flush() {
        n_flush();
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

    @Override // java.io.Writer
    public void write(char[] cArr, int i, int i2) {
        n_write(cArr, i, i2);
    }
}
