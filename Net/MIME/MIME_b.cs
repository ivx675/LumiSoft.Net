using System;
using System.IO;
using System.Collections.Generic;
using System.Text;

namespace LumiSoft.Net.MIME
{
    /// <summary>
    /// Represents the body of a MIME entity.
    /// </summary>
    /// <remarks>
    /// Derived classes implement specific MIME body types such as text,
    /// multipart, message, image, audio, video, and application bodies.
    /// </remarks>
    public abstract class MIME_b
    {
        private MIME_Entity?       m_pEntity      = null;
        private MIME_h_ContentType m_pContentType;

        /// <summary>
        /// Initializes a new instance of the <see cref="MIME_b"/> class.
        /// </summary>
        /// <param name="contentType">
        /// Content-Type associated with this MIME body.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Raised when <paramref name="contentType"/> is
        /// <see langword="null"/>.
        /// </exception>
        public MIME_b(MIME_h_ContentType contentType)
        {
            if(contentType == null){
                throw new ArgumentNullException(nameof(contentType));
            }

            m_pContentType = contentType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MIME_b"/> class
        /// with a default <c>text/plain</c> content type.
        /// </summary>
        internal MIME_b()
        {
            m_pContentType = new MIME_h_ContentType("text/plain");
        }

        #region method Dispose

        /// <summary>
        /// Releases all resources used by this instance.
        /// </summary>
        /// <remarks>
        /// If this instance owns a backing stream, the stream is disposed.
        /// </remarks>
        internal virtual void Dispose()
        {
        }

        #endregion


        #region method SetParent

        /// <summary>
        /// Associates this MIME body with its parent entity.
        /// </summary>
        /// <param name="entity">
        /// The MIME entity that owns this body.
        /// </param>
        /// <param name="setContentType">
        /// Specifies whether the parent entity's Content-Type header should be
        /// updated to match this body's media type when necessary.
        /// </param>
        internal virtual void SetParent(MIME_Entity entity,bool setContentType)
        {
            m_pEntity = entity;

            // Owner entity has no content-type or has different content-type, just add/overwrite it.
            if(setContentType && (entity.ContentType == null || !string.Equals(entity.ContentType.TypeWithSubtype,this.MediaType,StringComparison.InvariantCultureIgnoreCase))){
                entity.ContentType = m_pContentType;
            }
        }

        #endregion

        #region method ToStreamAsync

        /// <summary>
        /// Writes the MIME body to the specified stream.
        /// </summary>
        /// <param name="stream">
        /// The stream to which the MIME body is written.
        /// </param>
        /// <param name="encoding">
        /// Specifies how header fields are encoded. When
        /// <see cref="HeaderEncoding.AsciiIfPossible"/> is used,
        /// ASCII-compatible encoding is preferred, with UTF-8 used when necessary.
        /// </param>
        /// <param name="reEncodeHeaders">
        /// Specifies whether header fields are regenerated and re-encoded.
        /// When <see langword="false"/>, unchanged parsed header fields retain
        /// their original representation.
        /// </param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="stream"/> is <see langword="null"/>.
        /// </exception>
        internal protected abstract Task ToStreamAsync(Stream stream,HeaderEncoding encoding,bool reEncodeHeaders,CancellationToken cancellationToken = default);

        #endregion


        #region Properties implementation

        /// <summary>
        /// Gets a value indicating whether the body has been modified.
        /// </summary>
        public abstract bool IsModified
        {
            get;
        }

        /// <summary>
        /// Gets the MIME entity that owns this body.
        /// </summary>
        /// <remarks>
        /// Returns <see langword="null"/> if the body is not bound to an entity.
        /// </remarks>
        public MIME_Entity? Entity
        {
            get{ return m_pEntity; }
        }

        /// <summary>
        /// Gets the MIME media type of this body, for example
        /// <c>text/plain</c>.
        /// </summary>
        public string MediaType
        {
            get{ return m_pContentType.TypeWithSubtype; }
        }


        /// <summary>
        /// Gets or sets the Content-Type header.
        /// </summary>
        internal MIME_h_ContentType ContentType
        {
            get{ return m_pContentType; }

            set{ m_pContentType = value; }
        }

        #endregion
    }
}
